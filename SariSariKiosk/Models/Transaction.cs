using SariSariKiosk.Data;

namespace SariSariKiosk.Models;

// BASE CLASS
public abstract class Transaction
{
    public List<CartItem> Items { get; set; } = new();
    public decimal Total => Items.Sum(i => i.Total);

    // Abstract method that derived classes MUST override (Polymorphism)
    public abstract SaleRecord ProcessSale(DataStore store, int receiptNo);
}

// DERIVED CLASS 1: Cash Payment
public class CashTransaction : Transaction
{
    public decimal Cash { get; set; }

    public override SaleRecord ProcessSale(DataStore store, int receiptNo)
    {
        return new SaleRecord
        {
            ReceiptNo = receiptNo,
            Total = Total,
            Cash = Cash,
            Change = Cash - Total,
            PaymentType = "Cash",
            Items = Items.Select(c => new SaleItemRecord { Name = c.Name, Price = c.Price, Qty = c.Qty }).ToList()
        };
    }
}

// DERIVED CLASS 2: Credit Payment
public class CreditTransaction : Transaction
{
    public string CustomerName { get; set; } = "";
    public string Note { get; set; } = "";

    public override SaleRecord ProcessSale(DataStore store, int receiptNo)
    {
        // Find or create customer for credit
        var cust = store.Customers.FirstOrDefault(c => c.Name.Equals(CustomerName, StringComparison.CurrentCultureIgnoreCase));
        if (cust == null) { cust = new Customer { Name = CustomerName }; store.Customers.Add(cust); }

        // Add to Utang entries
        cust.Entries.Add(new UtangEntry { Amount = Total, Note = Note });
        store.Save();

        return new SaleRecord
        {
            ReceiptNo = receiptNo,
            Total = Total,
            Cash = 0,
            Change = 0,
            PaymentType = "Credit",
            CustomerName = CustomerName,
            Note = Note,
            Items = Items.Select(c => new SaleItemRecord { Name = c.Name, Price = c.Price, Qty = c.Qty }).ToList()
        };
    }
}