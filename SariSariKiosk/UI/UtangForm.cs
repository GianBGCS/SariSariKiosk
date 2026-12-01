using System.ComponentModel;
using SariSariKiosk.Data;
using SariSariKiosk.Models;

namespace SariSariKiosk.UI;

public partial class UtangForm : Form
{
    readonly DataStore _store;

    // Parameterless ctor for the WinForms designer.
    public UtangForm() : this(new DataStore()) { }

    public UtangForm(DataStore store)
    {
        _store = store;
        InitializeComponent();
        if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;

        _customers.SelectedIndexChanged += (_, _) => ShowEntries();
        _btnAddUtang.Click += (_, _) => AddUtang();
        _btnPay.Click += (_, _) => AddPayment();
        _btnDelete.Click += (_, _) => DeleteCustomer();
        _btnClose.Click += (_, _) => Close();

        Refill();
    }

    Customer Selected => _customers.SelectedIndex >= 0 && _customers.SelectedIndex < Sorted().Count
        ? Sorted()[_customers.SelectedIndex] : null;

    List<Customer> Sorted() => _store.Customers
        .OrderBy(c => c.Name, StringComparer.CurrentCultureIgnoreCase).ToList();

    void Refill(string select = null)
    {
        _customers.Items.Clear();
        foreach (var c in Sorted())
            _customers.Items.Add($"{Pad(c.Name, 16)} {c.Balance,9:N2}");
        if (_customers.Items.Count > 0)
        {
            int idx = select == null ? 0
                : Math.Max(0, Sorted().FindIndex(c =>
                    c.Name.Equals(select, StringComparison.CurrentCultureIgnoreCase)));
            _customers.SelectedIndex = idx;
        }
        else ShowEntries();
    }

    static string Pad(string s, int n) => s.Length > n ? s[..n] : s.PadRight(n);

    void ShowEntries()
    {
        _entries.Items.Clear();
        var c = Selected;
        if (c == null) { _balance.Text = "NO CREDIT"; return; }
        foreach (var e in c.Entries.OrderByDescending(x => x.Date))
        {
            var li = new ListViewItem(e.Date.ToString("MM/dd/yy hh:mm tt"));
            li.SubItems.Add(string.IsNullOrEmpty(e.Note) ? (e.Amount < 0 ? "Payment" : "Credit") : e.Note);
            li.SubItems.Add(e.Amount.ToString("N2"));
            li.ForeColor = e.Amount < 0 ? PixelTheme.Green : PixelTheme.Red;
            _entries.Items.Add(li);
        }
        _balance.Text = $"{c.Name}  -  TOTAL CREDIT: {PixelTheme.Peso(c.Balance)}";
    }

    void AddUtang()
    {
        using var d = new EntryDialog("NEW CREDIT",
            _store.Customers.Select(c => c.Name), true, true, true, Selected?.Name);
        if (d.ShowDialog(this) != DialogResult.OK) return;
        AddEntry(d.CustomerName, d.Amount, d.Note);
    }

    void AddPayment()
    {
        var c = Selected;
        if (c == null) { MessageBox.Show("Please select a customer first."); return; }
        using var d = new EntryDialog($"PAYMENT FROM {c.Name.ToUpper()}",
            Array.Empty<string>(), false, true, false);
        if (d.ShowDialog(this) != DialogResult.OK) return;
        c.Entries.Add(new UtangEntry { Amount = -d.Amount, Note = "Payment" });
        _store.Save();
        Refill(c.Name);
    }

    void DeleteCustomer()
    {
        var c = Selected;
        if (c == null) return;
        string warn = c.Balance > 0
            ? $"{c.Name} still owes {PixelTheme.Peso(c.Balance)}. Delete anyway?"
            : $"Delete {c.Name}?";
        if (MessageBox.Show(warn, "Delete", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
        _store.Customers.Remove(c);
        _store.Save();
        Refill();
    }

    void AddEntry(string name, decimal amount, string note)
    {
        var c = _store.Customers.FirstOrDefault(x =>
            x.Name.Equals(name, StringComparison.CurrentCultureIgnoreCase));
        if (c == null) { c = new Customer { Name = name }; _store.Customers.Add(c); }
        c.Entries.Add(new UtangEntry { Amount = amount, Note = note });
        _store.Save();
        Refill(c.Name);
    }
}