using SariSariKiosk.Data;

namespace SariSariKiosk.Models;

// BASE CLASS (abstraction + encapsulation)
public abstract class Transaction
{
    private readonly List<CartItem> _items;          // private field: only this class can change it

    public IReadOnlyList<CartItem> Items => _items;  // read-only view for outside code
    public decimal Total => _items.Sum(i => i.Total);

    protected Transaction(IEnumerable<CartItem> items)
    {
        if (items == null) throw new ArgumentNullException(nameof(items));
        // Snapshot copy so clearing the cart in the UI can never change a finished sale.
        _items = items.Select(i => new CartItem(i.Name, i.Price, i.Qty)).ToList();
        if (_items.Count == 0) throw new ArgumentException("A transaction needs at least one item.", nameof(items));
    }

    // Derived classes MUST override this (polymorphism).
    public abstract SaleRecord ProcessSale(DataStore store, int receiptNo);

    protected List<SaleItemRecord> ToSaleItems() =>
        _items.Select(c => new SaleItemRecord { Name = c.Name, Price = c.Price, Qty = c.Qty }).ToList();
}

// DERIVED CLASS 1: Cash payment (inheritance)
public class CashTransaction : Transaction
{
    public decimal Cash { get; }

    public CashTransaction(IEnumerable<CartItem> items, decimal cash) : base(items)
    {
        if (cash < Total) throw new ArgumentException("Cash is less than the total.", nameof(cash));
        Cash = cash;
    }

    public override SaleRecord ProcessSale(DataStore store, int receiptNo)
    {
        return new SaleRecord
        {
            ReceiptNo = receiptNo,
            Total = Total,
            Cash = Cash,
            Change = Cash - Total,
            PaymentType = "Cash",
            Items = ToSaleItems()
        };
    }
}

// DERIVED CLASS 2: Credit (utang) payment (inheritance)
public class CreditTransaction : Transaction
{
    public string CustomerName { get; }
    public string Note { get; }

    public CreditTransaction(IEnumerable<CartItem> items, string customerName, string note = "") : base(items)
    {
        if (string.IsNullOrWhiteSpace(customerName))
            throw new ArgumentException("Customer name is required for credit.", nameof(customerName));
        CustomerName = customerName.Trim();
        Note = note ?? "";
    }

    public override SaleRecord ProcessSale(DataStore store, int receiptNo)
    {
        // Find or create the customer
        var cust = store.Customers.FirstOrDefault(c => c.Name.Equals(CustomerName, StringComparison.CurrentCultureIgnoreCase));
        if (cust == null) { cust = new Customer { Name = CustomerName }; store.Customers.Add(cust); }

        // Add to the utang ledger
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
            Items = ToSaleItems()
        };
    }
}