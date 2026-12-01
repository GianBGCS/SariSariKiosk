using SariSariKiosk.Data;
using SariSariKiosk.Models;

namespace SariSariKiosk.UI;

public class MainForm : Form
{
    readonly DataStore _store = DataStore.Load();
    readonly List<CartItem> _cart = new();

    readonly StoreHeader _header = new();
    readonly FlowLayoutPanel _shelf = new();
    readonly ListView _list = new();
    readonly LcdPanel _lcd = new();
    string _cash = "";

    // Typeable text box for the checkout
    TextBox _cashBox;

    public MainForm()
    {
        Text = "Sari-Sari Kiosk";
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(1366, 768);
        MinimumSize = new Size(1100, 650);
        BackColor = PixelTheme.WoodDark;
        DoubleBuffered = true;
        KeyPreview = true;
        KeyDown += OnKey;

        BuildHeader();
        BuildBody();
        RebuildShelf();
        Refresh_();
    }

    // ---------- layout ----------
    void BuildHeader()
    {
        _header.Dock = DockStyle.Top;
        _header.Height = 130;
        _header.StoreName = _store.StoreName;

        var utang = new PixelButton { Text = "CREDIT LIST", FaceColor = PixelTheme.Red, TextColor = Color.White, Size = new Size(190, 46) };
        var presyo = new PixelButton { Text = "PRICES", FaceColor = PixelTheme.Blue, TextColor = Color.White, Size = new Size(150, 46) };
        utang.Click += (_, _) => { using var f = new UtangForm(_store); f.ShowDialog(this); };
        presyo.Click += (_, _) =>
        {
            using var f = new PriceForm(_store);
            if (f.ShowDialog(this) == DialogResult.OK) { RebuildShelf(); }
        };
        _header.Controls.Add(utang);
        _header.Controls.Add(presyo);
        _header.Resize += (_, _) =>
        {
            int y = _header.Height - 62;
            presyo.Location = new Point(_header.Width - presyo.Width - 20, y);
            utang.Location = new Point(presyo.Left - utang.Width - 12, y);
        };
        Controls.Add(_header);
    }

    void BuildBody()
    {
        var body = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 3,
            RowCount = 1,
            Padding = new Padding(10),
            BackColor = PixelTheme.WoodDark
        };
        body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 46));
        body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 29));
        body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));

        body.Controls.Add(BuildShelfPanel(), 0, 0);
        body.Controls.Add(BuildListahanPanel(), 1, 0);
        body.Controls.Add(BuildComputerPanel(), 2, 0);
        Controls.Add(body);
        body.BringToFront(); // fill area under the docked header
    }

    Control BuildShelfPanel()
    {
        var p = new PixelPanel { Dock = DockStyle.Fill, Face = PixelTheme.Wood, Title = "SHELF", Padding = new Padding(12, 44, 12, 12), Margin = new Padding(4) };
        _shelf.Dock = DockStyle.Fill;
        _shelf.AutoScroll = true;
        _shelf.WrapContents = true;
        _shelf.BackColor = PixelTheme.WoodLite;
        p.Controls.Add(_shelf);
        return p;
    }

    Control BuildListahanPanel()
    {
        var p = new PixelPanel { Dock = DockStyle.Fill, Face = PixelTheme.Paper, Title = "CART", Padding = new Padding(12, 44, 12, 12), Margin = new Padding(4) };
        _list.Dock = DockStyle.Fill;
        _list.View = View.Details;
        _list.FullRowSelect = true;
        _list.HideSelection = false;
        _list.MultiSelect = false;
        _list.HeaderStyle = ColumnHeaderStyle.Nonclickable;
        _list.BackColor = Color.White;
        _list.ForeColor = PixelTheme.Ink;
        _list.Font = new Font("Consolas", 11f, FontStyle.Bold);
        _list.BorderStyle = BorderStyle.FixedSingle;
        _list.Columns.Add("ITEM", 150);
        _list.Columns.Add("QTY", 50, HorizontalAlignment.Center);
        _list.Columns.Add("PRICE", 90, HorizontalAlignment.Right);
        _list.Resize += (_, _) =>
        {
            int w = _list.ClientSize.Width;
            _list.Columns[1].Width = 50;
            _list.Columns[2].Width = 92;
            _list.Columns[0].Width = Math.Max(80, w - 50 - 92);
        };

        var bar = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 56, BackColor = PixelTheme.Paper, Padding = new Padding(0, 8, 0, 0) };
        var plus = new PixelButton { Text = "+", FaceColor = PixelTheme.Green, TextColor = Color.White, Size = new Size(54, 44), Margin = new Padding(0, 0, 6, 0) };
        var minus = new PixelButton { Text = "-", FaceColor = PixelTheme.Yellow, Size = new Size(54, 44), Margin = new Padding(0, 0, 6, 0) };
        var remove = new PixelButton { Text = "REMOVE", FaceColor = PixelTheme.Red, TextColor = Color.White, Size = new Size(90, 44), Margin = new Padding(0, 0, 6, 0) };
        var clear = new PixelButton { Text = "CLEAR", FaceColor = PixelTheme.WoodDark, TextColor = Color.White, Size = new Size(80, 44) };
        plus.Click += (_, _) => ChangeQty(+1);
        minus.Click += (_, _) => ChangeQty(-1);
        remove.Click += (_, _) => RemoveSelected();
        clear.Click += (_, _) => ClearAll();
        bar.Controls.AddRange(new Control[] { plus, minus, remove, clear });

        p.Controls.Add(_list);
        p.Controls.Add(bar);
        return p;
    }

    Control BuildComputerPanel()
    {
        var p = new PixelPanel { Dock = DockStyle.Fill, Face = Color.FromArgb(120, 130, 150), Title = "REGISTER", Padding = new Padding(12, 44, 12, 12), Margin = new Padding(4) };

        var t = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 5, BackColor = Color.Transparent };
        t.RowStyles.Add(new RowStyle(SizeType.Absolute, 130));  // lcd
        t.RowStyles.Add(new RowStyle(SizeType.Absolute, 52));   // quick bills
        t.RowStyles.Add(new RowStyle(SizeType.Percent, 100));   // numpad
        t.RowStyles.Add(new RowStyle(SizeType.Absolute, 52));   // exact / clear
        t.RowStyles.Add(new RowStyle(SizeType.Absolute, 108));  // pay / utang

        _lcd.Dock = DockStyle.Fill;
        _lcd.Margin = new Padding(0, 0, 0, 6);
        t.Controls.Add(_lcd, 0, 0);

        // Typeable cash box overlay
        _cashBox = new TextBox
        {
            Font = PixelTheme.Pixel(12, FontStyle.Bold),
            BackColor = PixelTheme.LcdBg,
            ForeColor = PixelTheme.LcdInk,
            BorderStyle = BorderStyle.None,
            TextAlign = HorizontalAlignment.Right,
            Visible = false
        };
        _cashBox.TextChanged += (_, _) => { _cash = _cashBox.Text; Refresh_(SelectedIndex); };
        _cashBox.KeyDown += (_, e) =>
        {
            if (e.KeyCode == Keys.Enter) { _cashBox.Visible = false; e.SuppressKeyPress = true; }
            if (e.KeyCode == Keys.Escape) { _cashBox.Visible = false; e.SuppressKeyPress = true; }
        };
        _cashBox.LostFocus += (_, _) => _cashBox.Visible = false;
        _lcd.Controls.Add(_cashBox);

        _lcd.Resize += (_, _) => PositionCashBox();
        _lcd.MouseClick += (_, e) =>
        {
            int rowH = (_lcd.Height - 12) / 3;
            int row = (e.Y - 6) / Math.Max(1, rowH);
            if (row == 1)   // CASH row
            {
                _cashBox.Text = _cash;
                PositionCashBox();
                _cashBox.Visible = true;
                _cashBox.BringToFront();
                _cashBox.Focus();
                _cashBox.SelectionStart = _cashBox.TextLength;
            }
        };

        // quick bills
        var bills = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 5, RowCount = 1 };
        for (int i = 0; i < 5; i++) bills.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20));
        foreach (var (amt, idx) in new[] { 20, 50, 100, 500, 1000 }.Select((a, i) => (a, i)))
        {
            var b = new PixelButton { Text = amt.ToString(), Dock = DockStyle.Fill, Margin = new Padding(2), FaceColor = PixelTheme.Paper };
            b.Font = PixelTheme.Pixel(8, FontStyle.Bold);
            int v = amt;
            b.Click += (_, _) => { _cash = v.ToString(); if (_cashBox != null) _cashBox.Text = _cash; Refresh_(); };
            bills.Controls.Add(b, idx, 0);
        }
        t.Controls.Add(bills, 0, 1);

        // numpad
        var pad = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 3, RowCount = 4 };
        for (int i = 0; i < 3; i++) pad.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33f));
        for (int i = 0; i < 4; i++) pad.RowStyles.Add(new RowStyle(SizeType.Percent, 25));
        string[] keys = { "7", "8", "9", "4", "5", "6", "1", "2", "3", ".", "0", "<" };
        for (int i = 0; i < keys.Length; i++)
        {
            string k = keys[i];
            var b = new PixelButton { Text = k, Dock = DockStyle.Fill, Margin = new Padding(2), FaceColor = Color.FromArgb(235, 235, 235) };
            b.Font = PixelTheme.Pixel(14, FontStyle.Bold);
            b.Click += (_, _) => PressKey(k);
            pad.Controls.Add(b, i % 3, i / 3);
        }
        t.Controls.Add(pad, 0, 2);

        // exact / clear
        var row = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1 };
        row.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        row.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        var exact = new PixelButton { Text = "EXACT", Dock = DockStyle.Fill, Margin = new Padding(2), FaceColor = PixelTheme.Blue, TextColor = Color.White };
        var clr = new PixelButton { Text = "C", Dock = DockStyle.Fill, Margin = new Padding(2), FaceColor = PixelTheme.Yellow };
        exact.Click += (_, _) => { _cash = Total().ToString("0.##"); if (_cashBox != null) _cashBox.Text = _cash; Refresh_(); };
        clr.Click += (_, _) => { _cash = ""; if (_cashBox != null) _cashBox.Text = _cash; Refresh_(); };
        row.Controls.Add(exact, 0, 0);
        row.Controls.Add(clr, 1, 0);
        t.Controls.Add(row, 0, 3);

        // pay / utang
        var act = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1 };
        act.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60));
        act.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40));
        var pay = new PixelButton { Text = "PAY", Dock = DockStyle.Fill, Margin = new Padding(2, 6, 2, 2), FaceColor = PixelTheme.Green, TextColor = Color.White };
        var utang = new PixelButton { Text = "CREDIT", Dock = DockStyle.Fill, Margin = new Padding(2, 6, 2, 2), FaceColor = PixelTheme.Red, TextColor = Color.White };
        pay.Font = PixelTheme.Pixel(12, FontStyle.Bold);
        pay.Click += (_, _) => Pay();
        utang.Click += (_, _) => PutOnTab();
        act.Controls.Add(pay, 0, 0);
        act.Controls.Add(utang, 1, 0);
        t.Controls.Add(act, 0, 4);

        p.Controls.Add(t);
        return p;
    }

    void PositionCashBox()
    {
        int rowH = (_lcd.Height - 12) / 3;
        int y = 6 + 1 * rowH;
        _cashBox.SetBounds(70, y + 2, _lcd.Width - 80, rowH - 4);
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

    // ---------- listahan / cart ----------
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

    // ---------- computer ----------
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
            if (dot >= 0 && _cash.Length - dot > 2) return; // max 2 decimals
            if (_cash == "0") _cash = "";
            _cash += k;
        }
        if (_cashBox != null) _cashBox.Text = _cash; // Keep textbox synced with numpad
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
        int no = _store.NextReceiptNo();
        _store.Save();

        string text = ReceiptBuilder.Build(_store.StoreName, no, _cart, total, 0, 0, $"Customer: {cust.Name}");
        using (var f = new ReceiptForm(text)) f.ShowDialog(this);
        NewTransaction();
    }
}