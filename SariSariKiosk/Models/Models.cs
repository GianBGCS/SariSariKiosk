namespace SariSariKiosk.Models;

public class Product
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N");
    public string Name { get; set; } = "Bagong Item";
    public decimal Price { get; set; }
    /// <summary>File name inside Assets\products, or a full path to an image.</summary>
    public string ImageFile { get; set; } = "";
}

public class CartItem
{
    public string Name { get; set; }
    public decimal Price { get; set; }
    public int Qty { get; set; }
    public decimal Total => Price * Qty;
}

public class UtangEntry
{
    public DateTime Date { get; set; } = DateTime.Now;
    public string Note { get; set; } = "";
    /// <summary>Positive = nag-utang, negative = nagbayad.</summary>
    public decimal Amount { get; set; }
}

public class Customer
{
    public string Name { get; set; } = "";
    public List<UtangEntry> Entries { get; set; } = new();
    public decimal Balance => Entries.Sum(e => e.Amount);
}
