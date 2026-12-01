using System.Text.Json;
using SariSariKiosk.Models;

namespace SariSariKiosk.Data;

/// <summary>Saves everything to %AppData%\SariSariKiosk\data.json</summary>
public class DataStore
{
    public string StoreName { get; set; } = "Tindahan ni Ate Yesha";
    public int LastReceiptNo { get; set; }
    public List<Product> Products { get; set; } = new();
    public List<Customer> Customers { get; set; } = new();

    static readonly string Dir = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "SariSariKiosk");
    static readonly string FilePath = Path.Combine(Dir, "data.json");

    public static string ImagesDir => Path.Combine(Dir, "images");

    public static DataStore Load()
    {
        try
        {
            if (File.Exists(FilePath))
            {
                var s = JsonSerializer.Deserialize<DataStore>(File.ReadAllText(FilePath));
                if (s != null && s.Products.Count > 0) return s;
            }
        }
        catch { /* corrupted file -> start fresh */ }

        var fresh = new DataStore { Products = Defaults() };
        fresh.Save();
        return fresh;
    }

    public void Save()
    {
        try
        {
            Directory.CreateDirectory(Dir);
            File.WriteAllText(FilePath,
                JsonSerializer.Serialize(this, new JsonSerializerOptions { WriteIndented = true }));
        }
        catch (Exception ex)
        {
            MessageBox.Show("Failed to save data:\n" + ex.Message);
        }
    }

    public int NextReceiptNo()
    {
        LastReceiptNo++;
        Save();
        return LastReceiptNo;
    }

    static List<Product> Defaults() => new()
    {
        // --- Original 15 Products ---
        new() { Name = "Mentos",            Price = 3m,   ImageFile = "mentos.png" },
        new() { Name = "Pancit Canton",     Price = 16m,  ImageFile = "lucky_me_pancit_canton.png" },
        new() { Name = "Ligo Sardines",     Price = 25m,  ImageFile = "ligo_sardines.png" },
        new() { Name = "Argentina Corned Beef", Price = 38m, ImageFile = "argentina_corned_beef.png" },
        new() { Name = "Century Tuna",      Price = 35m,  ImageFile = "century_tuna.png" },
        new() { Name = "Kopiko",            Price = 2m,   ImageFile = "kopiko.png" },
        new() { Name = "Bear Brand",        Price = 30m,  ImageFile = "bear_brand.png" },
        new() { Name = "Asin (Salt)",       Price = 10m,  ImageFile = "salt.png" },
        new() { Name = "Paminta (Pepper)",  Price = 5m,   ImageFile = "pepper.png" },
        new() { Name = "Mantika",           Price = 15m,  ImageFile = "cooking_oil.png" },
        new() { Name = "Silver Swan Toyo",  Price = 12m,  ImageFile = "silver_swan_soy_sauce.png" },
        new() { Name = "Datu Puti Suka",    Price = 12m,  ImageFile = "datu_puti_vinegar.png" },
        new() { Name = "Palmolive",         Price = 8m,   ImageFile = "palmolive.png" },
        new() { Name = "Surf",              Price = 9m,   ImageFile = "surf.png" },
        new() { Name = "Safeguard",         Price = 25m,  ImageFile = "safeguard.png" },

        // --- NEW BATCH (Sorted alphabetically by .png filename) ---
        new() { Name = "Ajinomoto",             Price = 5m,  ImageFile = "ajinomoto.png" },
        new() { Name = "Ariel",                 Price = 8m,  ImageFile = "ariel.png" },
        new() { Name = "C2 Apple Green Tea",    Price = 20m, ImageFile = "c2_apple.png" },
        new() { Name = "Chippy",                Price = 10m, ImageFile = "chippy.png" },
        new() { Name = "Coca-Cola",             Price = 20m, ImageFile = "coca_cola.png" },
        new() { Name = "Colgate",               Price = 20m, ImageFile = "colgate.png" },
        new() { Name = "Downy",                 Price = 8m,  ImageFile = "downy.png" },
        new() { Name = "Fudgee Barr",           Price = 10m, ImageFile = "fudgee_barr.png" },
        new() { Name = "Hansel Mocha Sandwich", Price = 10m, ImageFile = "hansel.png" },
        new() { Name = "Head & Shoulders",      Price = 10m, ImageFile = "head_and_shoulders.png" },
        new() { Name = "Knorr Sinigang Mix",    Price = 15m, ImageFile = "knorr_sinigang.png" },
        new() { Name = "Magic Flakes",          Price = 10m, ImageFile = "magic_flakes.png" },
        new() { Name = "Magic Sarap",           Price = 5m,  ImageFile = "magic_sarap.png" },
        new() { Name = "Mama Sita's",           Price = 10m, ImageFile = "mama_sitas.png" },
        new() { Name = "Mang Tomas Lechon Sauce",Price = 25m,ImageFile = "mang_tomas.png" },
        new() { Name = "Marlboro",              Price = 13m, ImageFile = "marlboro.png" },
        new() { Name = "Nips",                  Price = 10m, ImageFile = "nips.png" },
        new() { Name = "Nova Multigrain Snacks",Price = 20m, ImageFile = "nova.png" },
        new() { Name = "Presto Creams",         Price = 10m, ImageFile = "presto_creams.png" },
        new() { Name = "RC Cola",               Price = 20m, ImageFile = "rc_cola.png" },
        new() { Name = "Red Horse Beer",        Price = 75m, ImageFile = "red_horse.png" },
        new() { Name = "SkyFlakes Crackers",    Price = 10m, ImageFile = "skyflakes.png" },
        new() { Name = "Sprite",                Price = 20m, ImageFile = "sprite.png" },
        new() { Name = "UFC Banana Ketchup",    Price = 25m, ImageFile = "ufc_banana_ketchup.png" },
        new() { Name = "Zonrox Original",       Price = 25m, ImageFile = "zonrox.png" },
    };
}