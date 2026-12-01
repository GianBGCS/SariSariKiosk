namespace SariSariKiosk.UI;

partial class MainForm
{
    private System.ComponentModel.IContainer components = null;

    private StoreHeader _header;
    private PixelButton _btnUtang;
    private PixelButton _btnPrices;
    private PixelButton _btnSales;

    private TableLayoutPanel _body;

    private PixelPanel _shelfPanel;
    private FlowLayoutPanel _shelf;

    private PixelPanel _listPanel;
    private ListView _list;
    private FlowLayoutPanel _cartBar;
    private PixelButton _btnPlus;
    private PixelButton _btnMinus;
    private PixelButton _btnRemove;
    private PixelButton _btnClear;

    private PixelPanel _registerPanel;
    private TableLayoutPanel _registerLayout;
    private LcdPanel _lcd;
    private TextBox _cashBox;
    private TableLayoutPanel _billsRow;
    private TableLayoutPanel _numpad;
    private TableLayoutPanel _row4;
    private PixelButton _btnExact;
    private PixelButton _btnClearCash;
    private TableLayoutPanel _actionRow;
    private PixelButton _btnPay;
    private PixelButton _btnCredit;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        this.components = new System.ComponentModel.Container();

        this._header = new StoreHeader();
        this._btnUtang = new PixelButton();
        this._btnPrices = new PixelButton();
        this._btnSales = new PixelButton();

        this._body = new TableLayoutPanel();

        this._shelfPanel = new PixelPanel();
        this._shelf = new FlowLayoutPanel();

        this._listPanel = new PixelPanel();
        this._list = new ListView();
        this._cartBar = new FlowLayoutPanel();
        this._btnPlus = new PixelButton();
        this._btnMinus = new PixelButton();
        this._btnRemove = new PixelButton();
        this._btnClear = new PixelButton();

        this._registerPanel = new PixelPanel();
        this._registerLayout = new TableLayoutPanel();
        this._lcd = new LcdPanel();
        this._cashBox = new TextBox();
        this._billsRow = new TableLayoutPanel();
        this._numpad = new TableLayoutPanel();
        this._row4 = new TableLayoutPanel();
        this._btnExact = new PixelButton();
        this._btnClearCash = new PixelButton();
        this._actionRow = new TableLayoutPanel();
        this._btnPay = new PixelButton();
        this._btnCredit = new PixelButton();

        this.SuspendLayout();

        // ---- Form ----
        this.Text = "Sari-Sari Kiosk";
        this.StartPosition = FormStartPosition.CenterScreen;
        this.ClientSize = new Size(1366, 768);
        this.MinimumSize = new Size(1100, 650);
        this.BackColor = PixelTheme.WoodDark;
        this.DoubleBuffered = true;
        this.KeyPreview = true;

        // ---- Header ----
        this._header.Dock = DockStyle.Top;
        this._header.Height = 130;
        this._header.StoreName = "Tindahan ni Ate Yesha";

        this._btnUtang.Text = "CREDIT LIST";
        this._btnUtang.FaceColor = PixelTheme.Red;
        this._btnUtang.TextColor = Color.White;
        this._btnUtang.Size = new Size(190, 46);
        this._btnUtang.Location = new Point(16, 60);

        this._btnPrices.Text = "PRICES";
        this._btnPrices.FaceColor = PixelTheme.Blue;
        this._btnPrices.TextColor = Color.White;
        this._btnPrices.Size = new Size(150, 46);
        this._btnPrices.Location = new Point(220, 60);

        this._btnSales.Text = "SALES";
        this._btnSales.FaceColor = PixelTheme.Green;
        this._btnSales.TextColor = Color.White;
        this._btnSales.Size = new Size(150, 46);
        this._btnSales.Location = new Point(380, 60);

        this._header.Controls.Add(this._btnUtang);
        this._header.Controls.Add(this._btnPrices);
        this._header.Controls.Add(this._btnSales);

        // ---- Body: 3 columns ----
        this._body.Dock = DockStyle.Fill;
        this._body.ColumnCount = 3;
        this._body.RowCount = 1;
        this._body.Padding = new Padding(10);
        this._body.BackColor = PixelTheme.WoodDark;
        this._body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 46));
        this._body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 29));
        this._body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));

        // ---- Shelf panel ----
        this._shelfPanel.Dock = DockStyle.Fill;
        this._shelfPanel.Face = PixelTheme.Wood;
        this._shelfPanel.Title = "SHELF";
        this._shelfPanel.Padding = new Padding(12, 44, 12, 12);
        this._shelfPanel.Margin = new Padding(4);

        this._shelf.Dock = DockStyle.Fill;
        this._shelf.AutoScroll = true;
        this._shelf.WrapContents = true;
        this._shelf.BackColor = PixelTheme.WoodLite;
        this._shelfPanel.Controls.Add(this._shelf);

        // ---- Cart panel ----
        this._listPanel.Dock = DockStyle.Fill;
        this._listPanel.Face = PixelTheme.Paper;
        this._listPanel.Title = "CART";
        this._listPanel.Padding = new Padding(12, 44, 12, 12);
        this._listPanel.Margin = new Padding(4);

        this._list.Dock = DockStyle.Fill;
        this._list.View = View.Details;
        this._list.FullRowSelect = true;
        this._list.HideSelection = false;
        this._list.MultiSelect = false;
        this._list.HeaderStyle = ColumnHeaderStyle.Nonclickable;
        this._list.BackColor = Color.White;
        this._list.ForeColor = PixelTheme.Ink;
        this._list.Font = new Font("Consolas", 11f, FontStyle.Bold);
        this._list.BorderStyle = BorderStyle.FixedSingle;
        this._list.Columns.Add("ITEM", 150);
        this._list.Columns.Add("QTY", 50, HorizontalAlignment.Center);
        this._list.Columns.Add("PRICE", 90, HorizontalAlignment.Right);

        this._cartBar.Dock = DockStyle.Bottom;
        this._cartBar.Height = 56;
        this._cartBar.BackColor = PixelTheme.Paper;
        this._cartBar.Padding = new Padding(0, 8, 0, 0);

        this._btnPlus.Text = "+";
        this._btnPlus.FaceColor = PixelTheme.Green;
        this._btnPlus.TextColor = Color.White;
        this._btnPlus.Size = new Size(54, 44);
        this._btnPlus.Margin = new Padding(0, 0, 6, 0);

        this._btnMinus.Text = "-";
        this._btnMinus.FaceColor = PixelTheme.Yellow;
        this._btnMinus.Size = new Size(54, 44);
        this._btnMinus.Margin = new Padding(0, 0, 6, 0);

        this._btnRemove.Text = "REMOVE";
        this._btnRemove.FaceColor = PixelTheme.Red;
        this._btnRemove.TextColor = Color.White;
        this._btnRemove.Size = new Size(90, 44);
        this._btnRemove.Margin = new Padding(0, 0, 6, 0);

        this._btnClear.Text = "CLEAR";
        this._btnClear.FaceColor = PixelTheme.WoodDark;
        this._btnClear.TextColor = Color.White;
        this._btnClear.Size = new Size(80, 44);

        this._cartBar.Controls.Add(this._btnPlus);
        this._cartBar.Controls.Add(this._btnMinus);
        this._cartBar.Controls.Add(this._btnRemove);
        this._cartBar.Controls.Add(this._btnClear);

        this._listPanel.Controls.Add(this._list);
        this._listPanel.Controls.Add(this._cartBar);

        // ---- Register panel ----
        this._registerPanel.Dock = DockStyle.Fill;
        this._registerPanel.Face = Color.FromArgb(120, 130, 150);
        this._registerPanel.Title = "REGISTER";
        this._registerPanel.Padding = new Padding(12, 44, 12, 12);
        this._registerPanel.Margin = new Padding(4);

        this._registerLayout.Dock = DockStyle.Fill;
        this._registerLayout.ColumnCount = 1;
        this._registerLayout.RowCount = 5;
        this._registerLayout.BackColor = Color.Transparent;
        this._registerLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 130));
        this._registerLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 52));
        this._registerLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        this._registerLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 52));
        this._registerLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 108));

        this._lcd.Dock = DockStyle.Fill;
        this._lcd.Margin = new Padding(0, 0, 0, 6);
        this._lcd.Controls.Add(this._cashBox);

        this._cashBox.Font = PixelTheme.Pixel(12, FontStyle.Bold);
        this._cashBox.BackColor = PixelTheme.LcdBg;
        this._cashBox.ForeColor = PixelTheme.LcdInk;
        this._cashBox.BorderStyle = BorderStyle.None;
        this._cashBox.TextAlign = HorizontalAlignment.Right;
        this._cashBox.Visible = false;

        this._billsRow.Dock = DockStyle.Fill;
        this._billsRow.ColumnCount = 5;
        this._billsRow.RowCount = 1;
        for (int i = 0; i < 5; i++)
            this._billsRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20));

        this._numpad.Dock = DockStyle.Fill;
        this._numpad.ColumnCount = 3;
        this._numpad.RowCount = 4;

        this._row4.Dock = DockStyle.Fill;
        this._row4.ColumnCount = 2;
        this._row4.RowCount = 1;
        this._row4.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        this._row4.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));

        this._btnExact.Text = "EXACT";
        this._btnExact.Dock = DockStyle.Fill;
        this._btnExact.Margin = new Padding(2);
        this._btnExact.FaceColor = PixelTheme.Blue;
        this._btnExact.TextColor = Color.White;

        this._btnClearCash.Text = "C";
        this._btnClearCash.Dock = DockStyle.Fill;
        this._btnClearCash.Margin = new Padding(2);
        this._btnClearCash.FaceColor = PixelTheme.Yellow;

        this._row4.Controls.Add(this._btnExact, 0, 0);
        this._row4.Controls.Add(this._btnClearCash, 1, 0);

        this._actionRow.Dock = DockStyle.Fill;
        this._actionRow.ColumnCount = 2;
        this._actionRow.RowCount = 1;
        this._actionRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60));
        this._actionRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40));

        this._btnPay.Text = "PAY";
        this._btnPay.Dock = DockStyle.Fill;
        this._btnPay.Margin = new Padding(2, 6, 2, 2);
        this._btnPay.FaceColor = PixelTheme.Green;
        this._btnPay.TextColor = Color.White;
        this._btnPay.Font = PixelTheme.Pixel(12, FontStyle.Bold);

        this._btnCredit.Text = "CREDIT";
        this._btnCredit.Dock = DockStyle.Fill;
        this._btnCredit.Margin = new Padding(2, 6, 2, 2);
        this._btnCredit.FaceColor = PixelTheme.Red;
        this._btnCredit.TextColor = Color.White;

        this._actionRow.Controls.Add(this._btnPay, 0, 0);
        this._actionRow.Controls.Add(this._btnCredit, 1, 0);

        this._registerLayout.Controls.Add(this._lcd, 0, 0);
        this._registerLayout.Controls.Add(this._billsRow, 0, 1);
        this._registerLayout.Controls.Add(this._numpad, 0, 2);
        this._registerLayout.Controls.Add(this._row4, 0, 3);
        this._registerLayout.Controls.Add(this._actionRow, 0, 4);

        this._registerPanel.Controls.Add(this._registerLayout);

        // ---- Assemble ----
        this._body.Controls.Add(this._shelfPanel, 0, 0);
        this._body.Controls.Add(this._listPanel, 1, 0);
        this._body.Controls.Add(this._registerPanel, 2, 0);

        this.Controls.Add(this._body);
        this.Controls.Add(this._header);

        this.ResumeLayout(false);
    }
}