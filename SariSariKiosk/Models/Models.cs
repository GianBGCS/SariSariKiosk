namespace SariSariKiosk.Models;

public class Product
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N");
    public string Name { get; set; } = "Bagong Item";
    public decimal Price { get; set; }
    public string ImageFile { get; set; } = "";
}

public class CartItem
{
    public string Name { get; set; }
    public decimal Price { get; set; }
    public int Qty { get; set; }
    public decimal Total => Price * Qty;

    public CartItem(string name, decimal price, int qty = 0)
    {
        Name = name;
        Price = price;
        Qty = qty;
    }
}

public class UtangEntry
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N");
    public DateTime Date { get; set; } = DateTime.Now;
    public string Note { get; set; } = "";
    /// <summary>Positive = nag-utang, negative = nagbayad.</summary>
    public decimal Amount { get; set; }
}

public class Customer
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N");
    public string Name { get; set; } = "";
    public List<UtangEntry> Entries { get; set; } = new();
    public decimal Balance => Entries.Sum(e => e.Amount);
}

public class SaleRecord
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N");
    public int ReceiptNo { get; set; }
    public DateTime Date { get; set; } = DateTime.Now;
    public decimal Total { get; set; }
    public decimal Cash { get; set; }
    public decimal Change { get; set; }
    public string PaymentType { get; set; } = "Cash";
    public string CustomerName { get; set; } = "";
    public string Note { get; set; } = "";
    public List<SaleItemRecord> Items { get; set; } = new();
}

public class SaleItemRecord
{
    public string Name { get; set; } = "";
    public decimal Price { get; set; }
    public int Qty { get; set; }
    public decimal Total => Price * Qty;
}