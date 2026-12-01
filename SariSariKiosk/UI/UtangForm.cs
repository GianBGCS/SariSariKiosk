using SariSariKiosk.Data;
using SariSariKiosk.Models;

namespace SariSariKiosk.UI;

/// <summary>Credit list: customers, their balances and history.</summary>
public class UtangForm : Form
{
    readonly DataStore _store;
    readonly ListBox _customers = new();
    readonly ListView _entries = new();
    readonly Label _balance = new();

    public UtangForm(DataStore store)
    {
        _store = store;
        Text = "Credit List";
        StartPosition = FormStartPosition.CenterParent;
        Size = new Size(960, 640);
        MinimumSize = new Size(820, 520);
        BackColor = PixelTheme.Wood;

        var title = new Label
        {
            Text = "CREDIT LIST",
            Dock = DockStyle.Top,
            Height = 50,
            Font = PixelTheme.Pixel(14, FontStyle.Bold),
            ForeColor = PixelTheme.Yellow,
            Padding = new Padding(14, 14, 0, 0)
        };

        // left: customers
        _customers.Dock = DockStyle.Left;
        _customers.Width = 320;
        _customers.Font = new Font("Consolas", 12f, FontStyle.Bold);
        _customers.BackColor = PixelTheme.Paper;
        _customers.ForeColor = PixelTheme.Ink;
        _customers.BorderStyle = BorderStyle.FixedSingle;
        _customers.ItemHeight = 28;
        _customers.SelectedIndexChanged += (_, _) => ShowEntries();

        // right: history
        _entries.Dock = DockStyle.Fill;
        _entries.View = View.Details;
        _entries.FullRowSelect = true;
        _entries.GridLines = true;
        _entries.BackColor = PixelTheme.Paper;
        _entries.Font = new Font("Consolas", 11f, FontStyle.Bold);
        _entries.Columns.Add("DATE", 150);
        _entries.Columns.Add("DETAILS", 250);
        _entries.Columns.Add("AMOUNT", 110, HorizontalAlignment.Right);

        _balance.Dock = DockStyle.Bottom;
        _balance.Height = 44;
        _balance.Font = PixelTheme.Pixel(12, FontStyle.Bold);
        _balance.ForeColor = Color.White;
        _balance.BackColor = PixelTheme.WoodDark;
        _balance.TextAlign = ContentAlignment.MiddleRight;
        _balance.Padding = new Padding(0, 0, 14, 0);

        var right = new Panel { Dock = DockStyle.Fill, Padding = new Padding(12, 0, 0, 0) };
        right.Controls.Add(_entries);
        right.Controls.Add(_balance);

        var bar = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 66, Padding = new Padding(10, 10, 0, 0), BackColor = PixelTheme.Wood };
        var addUtang = new PixelButton { Text = "+ CREDIT", FaceColor = PixelTheme.Red, TextColor = Color.White, Size = new Size(150, 44) };
        var pay = new PixelButton { Text = "PAY", FaceColor = PixelTheme.Green, TextColor = Color.White, Size = new Size(140, 44) };
        var del = new PixelButton { Text = "DELETE CUSTOMER", FaceColor = PixelTheme.Yellow, Size = new Size(200, 44) };
        var close = new PixelButton { Text = "CLOSE", FaceColor = PixelTheme.Blue, TextColor = Color.White, Size = new Size(130, 44) };
        addUtang.Click += (_, _) => AddUtang();
        pay.Click += (_, _) => AddPayment();
        del.Click += (_, _) => DeleteCustomer();
        close.Click += (_, _) => Close();
        bar.Controls.AddRange(new Control[] { addUtang, pay, del, close });

        Controls.Add(right);
        Controls.Add(_customers);
        Controls.Add(bar);
        Controls.Add(title);
        Refill();
    }

    Customer Selected => _customers.SelectedIndex >= 0 && _customers.SelectedIndex < Sorted().Count
        ? Sorted()[_customers.SelectedIndex] : null;

    List<Customer> Sorted() => _store.Customers.OrderBy(c => c.Name, StringComparer.CurrentCultureIgnoreCase).ToList();

    void Refill(string select = null)
    {
        _customers.Items.Clear();
        foreach (var c in Sorted())
            _customers.Items.Add($"{Pad(c.Name, 16)} {c.Balance,9:N2}");
        if (_customers.Items.Count > 0)
        {
            int idx = select == null ? 0 : Math.Max(0, Sorted().FindIndex(c => c.Name.Equals(select, StringComparison.CurrentCultureIgnoreCase)));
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
        using var d = new EntryDialog("NEW CREDIT", _store.Customers.Select(c => c.Name), true, true, true, Selected?.Name);
        if (d.ShowDialog(this) != DialogResult.OK) return;
        AddEntry(d.CustomerName, d.Amount, d.Note);
    }

    void AddPayment()
    {
        var c = Selected;
        if (c == null) { MessageBox.Show("Please select a customer first."); return; }
        using var d = new EntryDialog($"PAYMENT FROM {c.Name.ToUpper()}", Array.Empty<string>(), false, true, false);
        if (d.ShowDialog(this) != DialogResult.OK) return;
        c.Entries.Add(new UtangEntry { Amount = -d.Amount, Note = "Payment" });
        _store.Save();
        Refill(c.Name);
    }

    void DeleteCustomer()
    {
        var c = Selected;
        if (c == null) return;
        string warn = c.Balance > 0 ? $"{c.Name} still owes {PixelTheme.Peso(c.Balance)}. Delete anyway?" : $"Delete {c.Name}?";
        if (MessageBox.Show(warn, "Delete", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
        _store.Customers.Remove(c);
        _store.Save();
        Refill();
    }

    void AddEntry(string name, decimal amount, string note)
    {
        var c = _store.Customers.FirstOrDefault(x => x.Name.Equals(name, StringComparison.CurrentCultureIgnoreCase));
        if (c == null) { c = new Customer { Name = name }; _store.Customers.Add(c); }
        c.Entries.Add(new UtangEntry { Amount = amount, Note = note });
        _store.Save();
        Refill(c.Name);
    }
}