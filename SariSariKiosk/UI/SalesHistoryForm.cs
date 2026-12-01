using SariSariKiosk.Data;
using SariSariKiosk.Models;
using System.ComponentModel;

namespace SariSariKiosk.UI;

public partial class SalesHistoryForm : Form
{
    readonly DataStore _store;

    public SalesHistoryForm() : this(new DataStore()) { }

    public SalesHistoryForm(DataStore store)
    {
        _store = store;
        InitializeComponent();
        if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;

        _dtFrom.Value = DateTime.Today.AddDays(-7);
        _dtTo.Value = DateTime.Today;

        _btnShow.Click += (_, _) => LoadSales();
        _btnClose.Click += (_, _) => Close();
        _salesList.SelectedIndexChanged += (_, _) => ShowItems();

        LoadSales();
    }

    void LoadSales()
    {
        var sales = _store.GetSales(_dtFrom.Value, _dtTo.Value);

        _salesList.BeginUpdate();
        _salesList.Items.Clear();
        foreach (var s in sales)
        {
            var li = new ListViewItem(s.ReceiptNo.ToString("D4"));
            li.SubItems.Add(s.Date.ToString("MM/dd/yy hh:mm tt"));
            li.SubItems.Add(s.PaymentType);
            li.SubItems.Add(s.CustomerName);
            li.SubItems.Add(s.Total.ToString("N2"));
            li.SubItems.Add(s.Cash.ToString("N2"));
            li.SubItems.Add(s.Change.ToString("N2"));
            li.Tag = s;
            li.ForeColor = s.PaymentType == "Credit" ? PixelTheme.Red : PixelTheme.Ink;
            _salesList.Items.Add(li);
        }
        _salesList.EndUpdate();

        decimal grand = sales.Sum(s => s.Total);
        decimal cash = sales.Where(s => s.PaymentType == "Cash").Sum(s => s.Total);
        decimal cred = sales.Where(s => s.PaymentType == "Credit").Sum(s => s.Total);
        int lineCount = sales.Sum(s => s.Items.Sum(i => i.Qty));

        _summary.Text = $"{sales.Count} sale(s)  |  {lineCount} item(s)  " +
                        $"|  TOTAL: {PixelTheme.Peso(grand)}  " +
                        $"|  CASH: {PixelTheme.Peso(cash)}  " +
                        $"|  CREDIT: {PixelTheme.Peso(cred)}";

        if (_salesList.Items.Count > 0) _salesList.Items[0].Selected = true;
        else _itemsList.Items.Clear();
    }

    void ShowItems()
    {
        _itemsList.Items.Clear();
        if (_salesList.SelectedItems.Count == 0) return;
        if (_salesList.SelectedItems[0].Tag is not SaleRecord s) return;

        foreach (var it in s.Items)
        {
            var li = new ListViewItem(it.Name);
            li.SubItems.Add(it.Qty.ToString());
            li.SubItems.Add(it.Price.ToString("N2"));
            li.SubItems.Add(it.Total.ToString("N2"));
            _itemsList.Items.Add(li);
        }
    }
}