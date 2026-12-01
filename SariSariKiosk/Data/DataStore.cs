using System.Globalization;
using System.Text.Json;
using Microsoft.Data.Sqlite;
using SariSariKiosk.Models;

namespace SariSariKiosk.Data;

/// <summary>Persists all data to %AppData%\SariSariKiosk\kiosk.db (SQLite).
/// Auto-migrates the old data.json (renamed to data.json.bak) on first launch.</summary>
public class DataStore
{
    public string StoreName { get; set; } = "Tindahan ni Ate Yesha";
    public int LastReceiptNo { get; set; }
    public List<Product> Products { get; set; } = new();
    public List<Customer> Customers { get; set; } = new();

    static readonly string Dir = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "SariSariKiosk");
    static readonly string DbPath = Path.Combine(Dir, "kiosk.db");
    static readonly string OldJsonPath = Path.Combine(Dir, "data.json");

    public static string ImagesDir => Path.Combine(Dir, "images");

    // ---------- connection / schema ----------

    static SqliteConnection Open()
    {
        Directory.CreateDirectory(Dir);
        var conn = new SqliteConnection($"Data Source={DbPath}");
        conn.Open();
        using (var pragma = conn.CreateCommand())
        {
            pragma.CommandText = "PRAGMA foreign_keys = ON;";
            pragma.ExecuteNonQuery();
        }
        return conn;
    }

    static void CreateSchema(SqliteConnection conn)
    {
        using var cmd = conn.CreateCommand();
        cmd.CommandText = @"
            CREATE TABLE IF NOT EXISTS Meta(Key TEXT PRIMARY KEY, Value TEXT);
            CREATE TABLE IF NOT EXISTS Products(
                Id TEXT PRIMARY KEY, Name TEXT NOT NULL, Price TEXT NOT NULL, ImageFile TEXT);
            CREATE TABLE IF NOT EXISTS Customers(Id TEXT PRIMARY KEY, Name TEXT NOT NULL);
            CREATE TABLE IF NOT EXISTS UtangEntries(
                Id TEXT PRIMARY KEY, CustomerId TEXT NOT NULL, Date TEXT NOT NULL,
                Note TEXT, Amount TEXT NOT NULL,
                FOREIGN KEY(CustomerId) REFERENCES Customers(Id) ON DELETE CASCADE);
            CREATE TABLE IF NOT EXISTS Sales(
                Id TEXT PRIMARY KEY, ReceiptNo INTEGER NOT NULL, Date TEXT NOT NULL,
                Total TEXT NOT NULL, Cash TEXT NOT NULL, Change TEXT NOT NULL,
                PaymentType TEXT NOT NULL, CustomerName TEXT, Note TEXT);
            CREATE TABLE IF NOT EXISTS SaleItems(
                Id TEXT PRIMARY KEY, SaleId TEXT NOT NULL, Name TEXT NOT NULL,
                Price TEXT NOT NULL, Qty INTEGER NOT NULL,
                FOREIGN KEY(SaleId) REFERENCES Sales(Id) ON DELETE CASCADE);
            CREATE INDEX IF NOT EXISTS IX_Sales_Date ON Sales(Date);
            CREATE INDEX IF NOT EXISTS IX_UtangEntries_Customer ON UtangEntries(CustomerId);
            CREATE INDEX IF NOT EXISTS IX_SaleItems_Sale ON SaleItems(SaleId);
        ";
        cmd.ExecuteNonQuery();
    }

    // ---------- load ----------

    public static DataStore Load()
    {
        Directory.CreateDirectory(Dir);
        var store = new DataStore();
        bool isNew = !File.Exists(DbPath);

        using var conn = Open();
        CreateSchema(conn);

        if (isNew)
        {
            bool migrated = false;
            if (File.Exists(OldJsonPath))
            {
                try { migrated = TryMigrateJson(conn, store); }
                catch { migrated = false; }
            }
            if (!migrated)
            {
                SeedDefaults(conn, store);
            }
            else
            {
                try { File.Move(OldJsonPath, OldJsonPath + ".bak", true); } catch { }
            }
        }

        store.ReadAll(conn);
        return store;
    }

    // ---------- save (bulk sync products / customers / utang entries) ----------

    public void Save()
    {
        try
        {
            using var conn = Open();
            using var tx = conn.BeginTransaction();

            using (var del = conn.CreateCommand())
            {
                del.Transaction = tx;
                del.CommandText = "DELETE FROM UtangEntries; DELETE FROM Customers; DELETE FROM Products;";
                del.ExecuteNonQuery();
            }

            WriteMeta(conn, tx, StoreName, LastReceiptNo);
            foreach (var p in Products) InsertProduct(conn, tx, p);
            foreach (var c in Customers)
            {
                InsertCustomer(conn, tx, c);
                foreach (var e in c.Entries) InsertUtangEntry(conn, tx, c.Id, e);
            }

            tx.Commit();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Failed to save data:\n" + ex.Message);
        }
    }

    // ---------- receipts / sales ----------

    public int NextReceiptNo()
    {
        LastReceiptNo++;
        try
        {
            using var conn = Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "INSERT INTO Meta(Key,Value) VALUES('LastReceiptNo',$v) " +
                              "ON CONFLICT(Key) DO UPDATE SET Value=$v";
            cmd.Parameters.AddWithValue("$v", LastReceiptNo.ToString(CultureInfo.InvariantCulture));
            cmd.ExecuteNonQuery();
        }
        catch { /* non-fatal; Save() will re-sync */ }
        return LastReceiptNo;
    }

    public void RecordSale(SaleRecord sale)
    {
        try
        {
            using var conn = Open();
            using var tx = conn.BeginTransaction();

            using (var cmd = conn.CreateCommand())
            {
                cmd.Transaction = tx;
                cmd.CommandText = @"INSERT INTO Sales
                    (Id,ReceiptNo,Date,Total,Cash,Change,PaymentType,CustomerName,Note)
                    VALUES($id,$n,$d,$t,$c,$ch,$p,$cn,$no)";
                cmd.Parameters.AddWithValue("$id", sale.Id);
                cmd.Parameters.AddWithValue("$n", sale.ReceiptNo);
                cmd.Parameters.AddWithValue("$d", sale.Date.ToString("o", CultureInfo.InvariantCulture));
                cmd.Parameters.AddWithValue("$t", sale.Total.ToString(CultureInfo.InvariantCulture));
                cmd.Parameters.AddWithValue("$c", sale.Cash.ToString(CultureInfo.InvariantCulture));
                cmd.Parameters.AddWithValue("$ch", sale.Change.ToString(CultureInfo.InvariantCulture));
                cmd.Parameters.AddWithValue("$p", sale.PaymentType ?? "Cash");
                cmd.Parameters.AddWithValue("$cn", sale.CustomerName ?? "");
                cmd.Parameters.AddWithValue("$no", sale.Note ?? "");
                cmd.ExecuteNonQuery();
            }

            foreach (var it in sale.Items)
            {
                using var cmd = conn.CreateCommand();
                cmd.Transaction = tx;
                cmd.CommandText = @"INSERT INTO SaleItems(Id,SaleId,Name,Price,Qty)
                                    VALUES($id,$s,$n,$p,$q)";
                cmd.Parameters.AddWithValue("$id", Guid.NewGuid().ToString("N"));
                cmd.Parameters.AddWithValue("$s", sale.Id);
                cmd.Parameters.AddWithValue("$n", it.Name ?? "");
                cmd.Parameters.AddWithValue("$p", it.Price.ToString(CultureInfo.InvariantCulture));
                cmd.Parameters.AddWithValue("$q", it.Qty);
                cmd.ExecuteNonQuery();
            }

            tx.Commit();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Failed to record sale:\n" + ex.Message);
        }
    }

    public List<SaleRecord> GetSales(DateTime from, DateTime to)
    {
        var list = new List<SaleRecord>();
        var lookup = new Dictionary<string, SaleRecord>();
        using var conn = Open();

        string fromIso = from.ToString("o", CultureInfo.InvariantCulture);
        string toIso = to.Date.AddDays(1).AddSeconds(-1).ToString("o", CultureInfo.InvariantCulture);

        using (var cmd = conn.CreateCommand())
        {
            cmd.CommandText = @"SELECT Id,ReceiptNo,Date,Total,Cash,Change,PaymentType,CustomerName,Note
                                FROM Sales WHERE Date >= $f AND Date <= $t ORDER BY Date DESC";
            cmd.Parameters.AddWithValue("$f", fromIso);
            cmd.Parameters.AddWithValue("$t", toIso);
            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                var s = new SaleRecord
                {
                    Id = r.GetString(0),
                    ReceiptNo = r.GetInt32(1),
                    Date = DateTime.Parse(r.GetString(2), CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind),
                    Total = decimal.Parse(r.GetString(3), CultureInfo.InvariantCulture),
                    Cash = decimal.Parse(r.GetString(4), CultureInfo.InvariantCulture),
                    Change = decimal.Parse(r.GetString(5), CultureInfo.InvariantCulture),
                    PaymentType = r.IsDBNull(6) ? "" : r.GetString(6),
                    CustomerName = r.IsDBNull(7) ? "" : r.GetString(7),
                    Note = r.IsDBNull(8) ? "" : r.GetString(8)
                };
                list.Add(s);
                lookup[s.Id] = s;
            }
        }

        if (list.Count > 0)
        {
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"SELECT SaleId,Name,Price,Qty FROM SaleItems
                                WHERE SaleId IN (SELECT Id FROM Sales WHERE Date >= $f AND Date <= $t)";
            cmd.Parameters.AddWithValue("$f", fromIso);
            cmd.Parameters.AddWithValue("$t", toIso);
            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                if (lookup.TryGetValue(r.GetString(0), out var s))
                {
                    s.Items.Add(new SaleItemRecord
                    {
                        Name = r.GetString(1),
                        Price = decimal.Parse(r.GetString(2), CultureInfo.InvariantCulture),
                        Qty = r.GetInt32(3)
                    });
                }
            }
        }

        return list;
    }

    // ---------- row helpers ----------

    static void WriteMeta(SqliteConnection conn, SqliteTransaction tx, string storeName, int lastNo)
    {
        using var cmd = conn.CreateCommand();
        cmd.Transaction = tx;
        cmd.CommandText =
            "INSERT INTO Meta(Key,Value) VALUES('StoreName',$s) ON CONFLICT(Key) DO UPDATE SET Value=$s;" +
            "INSERT INTO Meta(Key,Value) VALUES('LastReceiptNo',$n) ON CONFLICT(Key) DO UPDATE SET Value=$n;";
        cmd.Parameters.AddWithValue("$s", storeName ?? "");
        cmd.Parameters.AddWithValue("$n", lastNo.ToString(CultureInfo.InvariantCulture));
        cmd.ExecuteNonQuery();
    }

    static void InsertProduct(SqliteConnection conn, SqliteTransaction tx, Product p)
    {
        using var cmd = conn.CreateCommand();
        cmd.Transaction = tx;
        cmd.CommandText = "INSERT INTO Products(Id,Name,Price,ImageFile) VALUES($id,$n,$p,$f)";
        cmd.Parameters.AddWithValue("$id", p.Id);
        cmd.Parameters.AddWithValue("$n", p.Name ?? "");
        cmd.Parameters.AddWithValue("$p", p.Price.ToString(CultureInfo.InvariantCulture));
        cmd.Parameters.AddWithValue("$f", p.ImageFile ?? "");
        cmd.ExecuteNonQuery();
    }

    static void InsertCustomer(SqliteConnection conn, SqliteTransaction tx, Customer c)
    {
        using var cmd = conn.CreateCommand();
        cmd.Transaction = tx;
        cmd.CommandText = "INSERT INTO Customers(Id,Name) VALUES($id,$n)";
        cmd.Parameters.AddWithValue("$id", c.Id);
        cmd.Parameters.AddWithValue("$n", c.Name ?? "");
        cmd.ExecuteNonQuery();
    }

    static void InsertUtangEntry(SqliteConnection conn, SqliteTransaction tx, string customerId, UtangEntry e)
    {
        using var cmd = conn.CreateCommand();
        cmd.Transaction = tx;
        cmd.CommandText = "INSERT INTO UtangEntries(Id,CustomerId,Date,Note,Amount) VALUES($id,$c,$d,$n,$a)";
        cmd.Parameters.AddWithValue("$id", e.Id);
        cmd.Parameters.AddWithValue("$c", customerId);
        cmd.Parameters.AddWithValue("$d", e.Date.ToString("o", CultureInfo.InvariantCulture));
        cmd.Parameters.AddWithValue("$n", e.Note ?? "");
        cmd.Parameters.AddWithValue("$a", e.Amount.ToString(CultureInfo.InvariantCulture));
        cmd.ExecuteNonQuery();
    }

    void ReadAll(SqliteConnection conn)
    {
        Products.Clear();
        Customers.Clear();

        using (var cmd = conn.CreateCommand())
        {
            cmd.CommandText = "SELECT Id,Name,Price,ImageFile FROM Products ORDER BY Name COLLATE NOCASE";
            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                Products.Add(new Product
                {
                    Id = r.GetString(0),
                    Name = r.GetString(1),
                    Price = decimal.Parse(r.GetString(2), CultureInfo.InvariantCulture),
                    ImageFile = r.IsDBNull(3) ? "" : r.GetString(3)
                });
            }
        }

        using (var cmd = conn.CreateCommand())
        {
            cmd.CommandText = "SELECT Id,Name FROM Customers ORDER BY Name COLLATE NOCASE";
            using var r = cmd.ExecuteReader();
            while (r.Read())
                Customers.Add(new Customer { Id = r.GetString(0), Name = r.GetString(1) });
        }

        using (var cmd = conn.CreateCommand())
        {
            cmd.CommandText = "SELECT Id,CustomerId,Date,Note,Amount FROM UtangEntries ORDER BY Date";
            using var r = cmd.ExecuteReader();
            var byId = Customers.ToDictionary(c => c.Id);
            while (r.Read())
            {
                if (!byId.TryGetValue(r.GetString(1), out var cust)) continue;
                cust.Entries.Add(new UtangEntry
                {
                    Id = r.GetString(0),
                    Date = DateTime.Parse(r.GetString(2), CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind),
                    Note = r.IsDBNull(3) ? "" : r.GetString(3),
                    Amount = decimal.Parse(r.GetString(4), CultureInfo.InvariantCulture)
                });
            }
        }

        using (var cmd = conn.CreateCommand())
        {
            cmd.CommandText = "SELECT Key,Value FROM Meta";
            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                string k = r.GetString(0), v = r.GetString(1);
                if (k == "StoreName" && !string.IsNullOrEmpty(v)) StoreName = v;
                else if (k == "LastReceiptNo" && int.TryParse(v, out var n)) LastReceiptNo = n;
            }
        }
    }

    // ---------- migration / seeding ----------

    static bool TryMigrateJson(SqliteConnection conn, DataStore target)
    {
        try
        {
            var json = File.ReadAllText(OldJsonPath);
            var old = JsonSerializer.Deserialize<DataStore>(json);
            if (old == null) return false;

            using var tx = conn.BeginTransaction();
            WriteMeta(conn, tx, old.StoreName, old.LastReceiptNo);

            foreach (var p in old.Products)
            {
                if (string.IsNullOrEmpty(p.Id)) p.Id = Guid.NewGuid().ToString("N");
                InsertProduct(conn, tx, p);
            }
            foreach (var c in old.Customers)
            {
                if (string.IsNullOrEmpty(c.Id)) c.Id = Guid.NewGuid().ToString("N");
                InsertCustomer(conn, tx, c);
                foreach (var e in c.Entries)
                {
                    if (string.IsNullOrEmpty(e.Id)) e.Id = Guid.NewGuid().ToString("N");
                    InsertUtangEntry(conn, tx, c.Id, e);
                }
            }
            tx.Commit();

            target.StoreName = old.StoreName;
            target.LastReceiptNo = old.LastReceiptNo;
            return true;
        }
        catch { return false; }
    }

    static void SeedDefaults(SqliteConnection conn, DataStore target)
    {
        var prods = Defaults();
        using var tx = conn.BeginTransaction();
        foreach (var p in prods) InsertProduct(conn, tx, p);
        WriteMeta(conn, tx, target.StoreName, 0);
        tx.Commit();
    }

    static List<Product> Defaults() => new()
    {
        new() { Name = "Mentos",                   Price = 3m,   ImageFile = "mentos.png" },
        new() { Name = "Pancit Canton",            Price = 16m,  ImageFile = "lucky_me_pancit_canton.png" },
        new() { Name = "Ligo Sardines",            Price = 25m,  ImageFile = "ligo_sardines.png" },
        new() { Name = "Argentina Corned Beef",    Price = 38m,  ImageFile = "argentina_corned_beef.png" },
        new() { Name = "Century Tuna",             Price = 35m,  ImageFile = "century_tuna.png" },
        new() { Name = "Kopiko",                   Price = 2m,   ImageFile = "kopiko.png" },
        new() { Name = "Bear Brand",               Price = 30m,  ImageFile = "bear_brand.png" },
        new() { Name = "Asin (Salt)",              Price = 10m,  ImageFile = "salt.png" },
        new() { Name = "Paminta (Pepper)",         Price = 5m,   ImageFile = "pepper.png" },
        new() { Name = "Mantika",                  Price = 15m,  ImageFile = "cooking_oil.png" },
        new() { Name = "Silver Swan Toyo",         Price = 12m,  ImageFile = "silver_swan_soy_sauce.png" },
        new() { Name = "Datu Puti Suka",           Price = 12m,  ImageFile = "datu_puti_vinegar.png" },
        new() { Name = "Palmolive",                Price = 8m,   ImageFile = "palmolive.png" },
        new() { Name = "Surf",                     Price = 9m,   ImageFile = "surf.png" },
        new() { Name = "Safeguard",                Price = 25m,  ImageFile = "safeguard.png" },
        new() { Name = "Ajinomoto",                Price = 5m,   ImageFile = "ajinomoto.png" },
        new() { Name = "Ariel",                    Price = 8m,   ImageFile = "ariel.png" },
        new() { Name = "C2 Apple Green Tea",       Price = 20m,  ImageFile = "c2_apple.png" },
        new() { Name = "Chippy",                   Price = 10m,  ImageFile = "chippy.png" },
        new() { Name = "Coca-Cola",                Price = 20m,  ImageFile = "coca_cola.png" },
        new() { Name = "Colgate",                  Price = 20m,  ImageFile = "colgate.png" },
        new() { Name = "Downy",                    Price = 8m,   ImageFile = "downy.png" },
        new() { Name = "Fudgee Barr",              Price = 10m,  ImageFile = "fudgee_barr.png" },
        new() { Name = "Hansel Mocha Sandwich",    Price = 10m,  ImageFile = "hansel.png" },
        new() { Name = "Head & Shoulders",         Price = 10m,  ImageFile = "head_and_shoulders.png" },
        new() { Name = "Knorr Sinigang Mix",       Price = 15m,  ImageFile = "knorr_sinigang.png" },
        new() { Name = "Magic Flakes",             Price = 10m,  ImageFile = "magic_flakes.png" },
        new() { Name = "Magic Sarap",              Price = 5m,   ImageFile = "magic_sarap.png" },
        new() { Name = "Mama Sita's",              Price = 10m,  ImageFile = "mama_sitas.png" },
        new() { Name = "Mang Tomas Lechon Sauce",  Price = 25m,  ImageFile = "mang_tomas.png" },
        new() { Name = "Marlboro",                 Price = 13m,  ImageFile = "marlboro.png" },
        new() { Name = "Nips",                     Price = 10m,  ImageFile = "nips.png" },
        new() { Name = "Nova Multigrain Snacks",   Price = 20m,  ImageFile = "nova.png" },
        new() { Name = "Presto Creams",            Price = 10m,  ImageFile = "presto_creams.png" },
        new() { Name = "RC Cola",                  Price = 20m,  ImageFile = "rc_cola.png" },
        new() { Name = "Red Horse Beer",           Price = 75m,  ImageFile = "red_horse.png" },
        new() { Name = "SkyFlakes Crackers",       Price = 10m,  ImageFile = "skyflakes.png" },
        new() { Name = "Sprite",                   Price = 20m,  ImageFile = "sprite.png" },
        new() { Name = "UFC Banana Ketchup",       Price = 25m,  ImageFile = "ufc_banana_ketchup.png" },
        new() { Name = "Zonrox Original",          Price = 25m,  ImageFile = "zonrox.png" },
    };
}