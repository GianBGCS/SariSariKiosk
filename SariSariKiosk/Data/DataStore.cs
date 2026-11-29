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
        new() { Name = "Safeguard",         Price = 28m,  ImageFile = "safeguard.png" },
    };
}