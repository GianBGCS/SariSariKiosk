using SariSariKiosk.Models;

namespace SariSariKiosk.Data;

public class CheckoutService
{
    private readonly DataStore _store;

    public CheckoutService(DataStore store)
    {
        _store = store;
    }

    // This method accepts the base class, demonstrating Polymorphism!
    public SaleRecord Checkout(Transaction transaction)
    {
        int receiptNo = _store.NextReceiptNo();
        SaleRecord record = transaction.ProcessSale(_store, receiptNo);
        _store.RecordSale(record);
        return record;
    }
}