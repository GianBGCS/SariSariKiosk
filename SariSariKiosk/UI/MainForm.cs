using System.ComponentModel;
using SariSariKiosk.Data;
using SariSariKiosk.Models;

namespace SariSariKiosk.UI;

public partial class MainForm : Form
{
    DataStore _store;
    readonly List<CartItem> _cart = new();
    string _cash = "";

    public MainForm()
    {
        InitializeComponent();

        // Designer shouldn't try to touch the DB.
        if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;

        _store = DataStore.Load();
        _header.StoreName = _store.StoreName;

        PopulateBills();
        PopulateNumpad();
        WireEvents();
        RebuildShelf();
        Refresh_();
    }

    // ---------- wiring ----------

    void WireEvents()
    {
        KeyDown += OnKey;

        _btnUtang.Click += (_, _) => { using var f = new UtangForm(_store); f.ShowDialog(this); };
        _btnPrices.Click += (_, _) =>
        {
            using var f = new PriceForm(_store);
            if (f.ShowDialog(this) == DialogResult.OK) RebuildShelf();
        };
        _btnSales.Click += (_, _) => { using var f = new SalesHistoryForm(_store); f.ShowDialog(this); };

        _header.Resize += (_, _) => LayoutHeaderButtons();
        LayoutHeaderButtons();

        _btnPlus.Click += (_, _) => ChangeQty(+1);
        _btnMinus.Click += (_, _) => ChangeQty(-1);
        _btnRemove.Click += (_, _) => RemoveSelected();
        _btnClear.Click += (_, _) => ClearAll();

        _list.Resize += (_, _) =>
        {
            int w = _list.ClientSize.Width;
            _list.Columns[1].Width = 50;
            _list.Columns[2].Width = 92;
            _list.Columns[0].Width = Math.Max(80, w - 50 - 92);
        };

        _cashBox.TextChanged += (_, _) => { _cash = _cashBox.Text; Refresh_(SelectedIndex); };
        _cashBox.KeyDown += (_, e) =>
        {
            if (e.KeyCode == Keys.Enter) { _cashBox.Visible = false; e.SuppressKeyPress = true; }
            if (e.KeyCode == Keys.Escape) { _cashBox.Visible = false; e.SuppressKeyPress = true; }
        };
        _cashBox.LostFocus += (_, _) => _cashBox.Visible = false;

        _lcd.Resize += (_, _) => PositionCashBox();
        _lcd.MouseClick += (_, e) =>
        {
            int rowH = (_lcd.Height - 12) / 3;
            int row = (e.Y - 6) / Math.Max(1, rowH);
            if (row == 1)
            {
                _cashBox.Text = _cash;
                PositionCashBox();
                _cashBox.Visible = true;
                _cashBox.BringToFront();
                _cashBox.Focus();
                _cashBox.SelectionStart = _cashBox.TextLength;
            }
        };

        _btnExact.Click += (_, _) => { _cash = Total().ToString("0.##"); _cashBox.Text = _cash; Refresh_(); };
        _btnClearCash.Click += (_, _) => { _cash = ""; _cashBox.Text = _cash; Refresh_(); };
        _btnPay.Click += (_, _) => Pay();
        _btnCredit.Click += (_, _) => PutOnTab();
    }

    void LayoutHeaderButtons()
    {
        int y = _header.Height - 62;
        _btnSales.Location = new Point(_header.Width - _btnSales.Width - 20, y);
        _btnPrices.Location = new Point(_btnSales.Left - _btnPrices.Width - 12, y);
        _btnUtang.Location = new Point(_btnPrices.Left - _btnUtang.Width - 12, y);
    }

    void PopulateBills()
    {
        foreach (var (amt, idx) in new[] { 20, 50, 100, 500, 1000 }.Select((a, i) => (a, i)))
        {
            var b = new PixelButton
            {
                Text = amt.ToString(),
                Dock = DockStyle.Fill,
                Margin = new Padding(2),
                FaceColor = PixelTheme.Paper,
                Font = PixelTheme.Pixel(8, FontStyle.Bold)
            };
            int v = amt;
            b.Click += (_, _) => { _cash = v.ToString(); _cashBox.Text = _cash; Refresh_(); };
            _billsRow.Controls.Add(b, idx, 0);
        }
    }

    void PopulateNumpad()
    {
        for (int i = 0; i < 3; i++) _numpad.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33f));
        for (int i = 0; i < 4; i++) _numpad.RowStyles.Add(new RowStyle(SizeType.Percent, 25));
        string[] keys = { "7", "8", "9", "4", "5", "6", "1", "2", "3", ".", "0", "<" };
        for (int i = 0; i < keys.Length; i++)
        {
            string k = keys[i];
            var b = new PixelButton
            {
                Text = k,
                Dock = DockStyle.Fill,
                Margin = new Padding(2),
                FaceColor = Color.FromArgb(235, 235, 235),
                Font = PixelTheme.Pixel(14, FontStyle.Bold)
            };
            b.Click += (_, _) => PressKey(k);
            _numpad.Controls.Add(b, i % 3, i / 3);
        }
    }

    void PositionCashBox()
    {
        if (_lcd.Width == 0 || _lcd.Height == 0) return;
        int rowH = (_lcd.Height - 12) / 3;
        int y = 6 + 1 * rowH;
        _cashBox.SetBounds(70, y + 2, Math.Max(40, _lcd.Width - 80), Math.Max(10, rowH - 4));
    }

    // ---------- shelf ----------

    void RebuildShelf()
    {
        _shelf.SuspendLayout();
        _shelf.Controls.Clear();
        foreach (var prod in _store.Products)
        {
            var tile = new ProductTile(prod);
            tile.Click += (_, _) => AddToCart(prod);
            _shelf.Controls.Add(tile);
        }
        _shelf.ResumeLayout();
    }

    // ---------- cart ----------

    void AddToCart(Product p)
    {
        var item = _cart.FirstOrDefault(c => c.Name == p.Name && c.Price == p.Price);
        if (item == null) _cart.Add(item = new CartItem { Name = p.Name, Price = p.Price, Qty = 0 });
        item.Qty++;
        Refresh_(_cart.IndexOf(item));
    }

    int SelectedIndex => _list.SelectedIndices.Count > 0 ? _list.SelectedIndices[0] : -1;

    void ChangeQty(int delta)
    {
        int i = SelectedIndex;
        if (i < 0) return;
        _cart[i].Qty += delta;
        if (_cart[i].Qty <= 0) { _cart.RemoveAt(i); i = Math.Min(i, _cart.Count - 1); }
        Refresh_(i);
    }

    void RemoveSelected()
    {
        int i = SelectedIndex;
        if (i < 0) return;
        _cart.RemoveAt(i);
        Refresh_(Math.Min(i, _cart.Count - 1));
    }

    void ClearAll()
    {
        if (_cart.Count == 0) return;
        if (MessageBox.Show("Clear the entire cart?", "Clear", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
        NewTransaction();
    }

    void NewTransaction()
    {
        _cart.Clear();
        _cash = "";
        if (_cashBox != null) _cashBox.Text = "";
        Refresh_();
    }

    decimal Total() => _cart.Sum(c => c.Total);

    decimal Cash() =>
        decimal.TryParse(_cash, System.Globalization.NumberStyles.Number,
                         System.Globalization.CultureInfo.InvariantCulture, out var v) ? v : 0m;

    void Refresh_(int select = -1)
    {
        _list.BeginUpdate();
        _list.Items.Clear();
        foreach (var c in _cart)
        {
            var li = new ListViewItem(c.Name);
            li.SubItems.Add(c.Qty.ToString());
            li.SubItems.Add(c.Total.ToString("N2"));
            _list.Items.Add(li);
        }
        if (select >= 0 && select < _list.Items.Count)
        {
            _list.Items[select].Selected = true;
            _list.Items[select].EnsureVisible();
        }
        _list.EndUpdate();
        _lcd.SetValues(Total(), Cash());
    }

    // ---------- numpad ----------

    void PressKey(string k)
    {
        if (k == "<") { if (_cash.Length > 0) _cash = _cash[..^1]; }
        else if (k == ".")
        {
            if (!_cash.Contains('.')) _cash = (_cash.Length == 0 ? "0" : _cash) + ".";
        }
        else
        {
            if (_cash.Length >= 9) return;
            int dot = _cash.IndexOf('.');
            if (dot >= 0 && _cash.Length - dot > 2) return;
            if (_cash == "0") _cash = "";
            _cash += k;
        }
        if (_cashBox != null) _cashBox.Text = _cash;
        Refresh_(SelectedIndex);
    }

    void OnKey(object sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.F11)
        {
            bool full = FormBorderStyle == FormBorderStyle.None;
            FormBorderStyle = full ? FormBorderStyle.Sizable : FormBorderStyle.None;
            WindowState = full ? FormWindowState.Normal : FormWindowState.Maximized;
        }
    }

    // ---------- pay / credit (now record sale rows) ----------

    void Pay()
    {
        if (_cart.Count == 0) { MessageBox.Show("The cart is empty.", "Pay"); return; }
        decimal total = Total(), cash = Cash();
        if (cash < total)
        {
            MessageBox.Show($"Short by {PixelTheme.Peso(total - cash)}.", "Pay");
            return;
        }
        decimal change = cash - total;
        int no = _store.NextReceiptNo();

        _store.RecordSale(new SaleRecord
        {
            ReceiptNo = no,
            Total = total,
            Cash = cash,
            Change = change,
            PaymentType = "Cash",
            Items = _cart.Select(c => new SaleItemRecord { Name = c.Name, Price = c.Price, Qty = c.Qty }).ToList()
        });

        string text = ReceiptBuilder.Build(_store.StoreName, no, _cart, total, cash, change);
        using (var f = new ReceiptForm(text)) f.ShowDialog(this);
        NewTransaction();
    }

    void PutOnTab()
    {
        if (_cart.Count == 0) { MessageBox.Show("The cart is empty.", "Credit"); return; }
        using var d = new EntryDialog("ADD TO CREDIT", _store.Customers.Select(c => c.Name), true, false, false);
        if (d.ShowDialog(this) != DialogResult.OK) return;

        decimal total = Total();
        string name = d.CustomerName;
        var cust = _store.Customers.FirstOrDefault(c => c.Name.Equals(name, StringComparison.CurrentCultureIgnoreCase));
        if (cust == null) { cust = new Customer { Name = name }; _store.Customers.Add(cust); }

        string note = string.Join(", ", _cart.Select(c => $"{c.Qty}x {c.Name}"));
        cust.Entries.Add(new UtangEntry { Amount = total, Note = note });
        _store.Save();

        int no = _store.NextReceiptNo();
        _store.RecordSale(new SaleRecord
        {
            ReceiptNo = no,
            Total = total,
            Cash = 0,
            Change = 0,
            PaymentType = "Credit",
            CustomerName = cust.Name,
            Note = note,
            Items = _cart.Select(c => new SaleItemRecord { Name = c.Name, Price = c.Price, Qty = c.Qty }).ToList()
        });

        string text = ReceiptBuilder.Build(_store.StoreName, no, _cart, total, 0, 0, $"Customer: {cust.Name}");
        using (var f = new ReceiptForm(text)) f.ShowDialog(this);
        NewTransaction();
    }
}