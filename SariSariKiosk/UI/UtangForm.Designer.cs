namespace SariSariKiosk.UI;

partial class UtangForm
{
    private System.ComponentModel.IContainer components = null;

    private Label _title;
    private ListBox _customers;
    private Panel _rightPanel;
    private ListView _entries;
    private Label _balance;
    private FlowLayoutPanel _bar;
    private PixelButton _btnAddUtang;
    private PixelButton _btnPay;
    private PixelButton _btnDelete;
    private PixelButton _btnClose;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        this._title = new Label();
        this._customers = new ListBox();
        this._rightPanel = new Panel();
        this._entries = new ListView();
        this._balance = new Label();
        this._bar = new FlowLayoutPanel();
        this._btnAddUtang = new PixelButton();
        this._btnPay = new PixelButton();
        this._btnDelete = new PixelButton();
        this._btnClose = new PixelButton();

        this.SuspendLayout();

        this.Text = "Credit List";
        this.StartPosition = FormStartPosition.CenterParent;
        this.Size = new Size(960, 640);
        this.MinimumSize = new Size(820, 520);
        this.BackColor = PixelTheme.Wood;

        // Title
        this._title.Text = "CREDIT LIST";
        this._title.Dock = DockStyle.Top;
        this._title.Height = 50;
        this._title.Font = PixelTheme.Pixel(14, FontStyle.Bold);
        this._title.ForeColor = PixelTheme.Yellow;
        this._title.Padding = new Padding(14, 14, 0, 0);

        // Customers
        this._customers.Dock = DockStyle.Left;
        this._customers.Width = 320;
        this._customers.Font = new Font("Consolas", 12f, FontStyle.Bold);
        this._customers.BackColor = PixelTheme.Paper;
        this._customers.ForeColor = PixelTheme.Ink;
        this._customers.BorderStyle = BorderStyle.FixedSingle;
        this._customers.ItemHeight = 28;

        // Right panel (entries + balance)
        this._rightPanel.Dock = DockStyle.Fill;
        this._rightPanel.Padding = new Padding(12, 0, 0, 0);

        this._entries.Dock = DockStyle.Fill;
        this._entries.View = View.Details;
        this._entries.FullRowSelect = true;
        this._entries.GridLines = true;
        this._entries.BackColor = PixelTheme.Paper;
        this._entries.Font = new Font("Consolas", 11f, FontStyle.Bold);
        this._entries.Columns.Add("DATE", 150);
        this._entries.Columns.Add("DETAILS", 250);
        this._entries.Columns.Add("AMOUNT", 110, HorizontalAlignment.Right);

        this._balance.Dock = DockStyle.Bottom;
        this._balance.Height = 44;
        this._balance.Font = PixelTheme.Pixel(12, FontStyle.Bold);
        this._balance.ForeColor = Color.White;
        this._balance.BackColor = PixelTheme.WoodDark;
        this._balance.TextAlign = ContentAlignment.MiddleRight;
        this._balance.Padding = new Padding(0, 0, 14, 0);

        this._rightPanel.Controls.Add(this._entries);
        this._rightPanel.Controls.Add(this._balance);

        // Bottom bar
        this._bar.Dock = DockStyle.Bottom;
        this._bar.Height = 66;
        this._bar.Padding = new Padding(10, 10, 0, 0);
        this._bar.BackColor = PixelTheme.Wood;

        this._btnAddUtang.Text = "+ CREDIT";
        this._btnAddUtang.FaceColor = PixelTheme.Red;
        this._btnAddUtang.TextColor = Color.White;
        this._btnAddUtang.Size = new Size(150, 44);

        this._btnPay.Text = "PAY";
        this._btnPay.FaceColor = PixelTheme.Green;
        this._btnPay.TextColor = Color.White;
        this._btnPay.Size = new Size(140, 44);

        this._btnDelete.Text = "DELETE CUSTOMER";
        this._btnDelete.FaceColor = PixelTheme.Yellow;
        this._btnDelete.Size = new Size(200, 44);

        this._btnClose.Text = "CLOSE";
        this._btnClose.FaceColor = PixelTheme.Blue;
        this._btnClose.TextColor = Color.White;
        this._btnClose.Size = new Size(130, 44);

        this._bar.Controls.Add(this._btnAddUtang);
        this._bar.Controls.Add(this._btnPay);
        this._bar.Controls.Add(this._btnDelete);
        this._bar.Controls.Add(this._btnClose);

        this.Controls.Add(this._rightPanel);
        this.Controls.Add(this._customers);
        this.Controls.Add(this._bar);
        this.Controls.Add(this._title);

        this.ResumeLayout(false);
    }
}