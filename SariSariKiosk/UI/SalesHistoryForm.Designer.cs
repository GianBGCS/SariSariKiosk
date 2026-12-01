namespace SariSariKiosk.UI;

partial class SalesHistoryForm
{
    private System.ComponentModel.IContainer components = null;

    private Label _title;
    private Panel _filterPanel;
    private Label _lblFrom;
    private DateTimePicker _dtFrom;
    private Label _lblTo;
    private DateTimePicker _dtTo;
    private PixelButton _btnShow;

    private TableLayoutPanel _split;
    private ListView _salesList;
    private ListView _itemsList;

    private Label _summary;
    private FlowLayoutPanel _bar;
    private PixelButton _btnClose;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        this._title = new Label();
        this._filterPanel = new Panel();
        this._lblFrom = new Label();
        this._dtFrom = new DateTimePicker();
        this._lblTo = new Label();
        this._dtTo = new DateTimePicker();
        this._btnShow = new PixelButton();
        this._split = new TableLayoutPanel();
        this._salesList = new ListView();
        this._itemsList = new ListView();
        this._summary = new Label();
        this._bar = new FlowLayoutPanel();
        this._btnClose = new PixelButton();

        this.SuspendLayout();

        this.Text = "Sales History";
        this.StartPosition = FormStartPosition.CenterParent;
        this.Size = new Size(1100, 700);
        this.MinimumSize = new Size(900, 560);
        this.BackColor = PixelTheme.Wood;

        // Title
        this._title.Text = "SALES HISTORY";
        this._title.Dock = DockStyle.Top;
        this._title.Height = 50;
        this._title.Font = PixelTheme.Pixel(14, FontStyle.Bold);
        this._title.ForeColor = PixelTheme.Yellow;
        this._title.Padding = new Padding(14, 14, 0, 0);

        // Filter bar
        this._filterPanel.Dock = DockStyle.Top;
        this._filterPanel.Height = 60;
        this._filterPanel.BackColor = PixelTheme.WoodDark;
        this._filterPanel.Padding = new Padding(14, 12, 0, 0);

        this._lblFrom.Text = "FROM";
        this._lblFrom.Font = PixelTheme.Pixel(9, FontStyle.Bold);
        this._lblFrom.ForeColor = PixelTheme.Paper;
        this._lblFrom.AutoSize = true;
        this._lblFrom.Location = new Point(14, 20);

        this._dtFrom.Format = DateTimePickerFormat.Short;
        this._dtFrom.Font = PixelTheme.Pixel(10);
        this._dtFrom.Location = new Point(74, 14);
        this._dtFrom.Size = new Size(130, 28);

        this._lblTo.Text = "TO";
        this._lblTo.Font = PixelTheme.Pixel(9, FontStyle.Bold);
        this._lblTo.ForeColor = PixelTheme.Paper;
        this._lblTo.AutoSize = true;
        this._lblTo.Location = new Point(224, 20);

        this._dtTo.Format = DateTimePickerFormat.Short;
        this._dtTo.Font = PixelTheme.Pixel(10);
        this._dtTo.Location = new Point(262, 14);
        this._dtTo.Size = new Size(130, 28);

        this._btnShow.Text = "SHOW";
        this._btnShow.FaceColor = PixelTheme.Blue;
        this._btnShow.TextColor = Color.White;
        this._btnShow.Size = new Size(120, 36);
        this._btnShow.Location = new Point(410, 10);

        this._filterPanel.Controls.Add(this._lblFrom);
        this._filterPanel.Controls.Add(this._dtFrom);
        this._filterPanel.Controls.Add(this._lblTo);
        this._filterPanel.Controls.Add(this._dtTo);
        this._filterPanel.Controls.Add(this._btnShow);

        // Split area: sales on top, items below
        this._split.Dock = DockStyle.Fill;
        this._split.ColumnCount = 1;
        this._split.RowCount = 2;
        this._split.RowStyles.Add(new RowStyle(SizeType.Percent, 55));
        this._split.RowStyles.Add(new RowStyle(SizeType.Percent, 45));

        this._salesList.Dock = DockStyle.Fill;
        this._salesList.View = View.Details;
        this._salesList.FullRowSelect = true;
        this._salesList.MultiSelect = false;
        this._salesList.GridLines = true;
        this._salesList.BackColor = PixelTheme.Paper;
        this._salesList.Font = new Font("Consolas", 11f, FontStyle.Bold);
        this._salesList.Columns.Add("RECEIPT#", 90, HorizontalAlignment.Left);
        this._salesList.Columns.Add("DATE", 190, HorizontalAlignment.Left);
        this._salesList.Columns.Add("TYPE", 90, HorizontalAlignment.Left);
        this._salesList.Columns.Add("CUSTOMER", 200, HorizontalAlignment.Left);
        this._salesList.Columns.Add("TOTAL", 120, HorizontalAlignment.Right);
        this._salesList.Columns.Add("CASH", 120, HorizontalAlignment.Right);
        this._salesList.Columns.Add("CHANGE", 120, HorizontalAlignment.Right);

        this._itemsList.Dock = DockStyle.Fill;
        this._itemsList.View = View.Details;
        this._itemsList.FullRowSelect = true;
        this._itemsList.GridLines = true;
        this._itemsList.BackColor = PixelTheme.Paper;
        this._itemsList.Font = new Font("Consolas", 11f, FontStyle.Bold);
        this._itemsList.Columns.Add("ITEM", 300, HorizontalAlignment.Left);
        this._itemsList.Columns.Add("QTY", 80, HorizontalAlignment.Center);
        this._itemsList.Columns.Add("PRICE", 120, HorizontalAlignment.Right);
        this._itemsList.Columns.Add("LINE TOTAL", 140, HorizontalAlignment.Right);

        this._split.Controls.Add(this._salesList, 0, 0);
        this._split.Controls.Add(this._itemsList, 0, 1);

        // Summary
        this._summary.Dock = DockStyle.Bottom;
        this._summary.Height = 44;
        this._summary.Font = PixelTheme.Pixel(10, FontStyle.Bold);
        this._summary.ForeColor = Color.White;
        this._summary.BackColor = PixelTheme.WoodDark;
        this._summary.TextAlign = ContentAlignment.MiddleRight;
        this._summary.Padding = new Padding(0, 0, 14, 0);

        // Bottom bar
        this._bar.Dock = DockStyle.Bottom;
        this._bar.Height = 66;
        this._bar.Padding = new Padding(10, 10, 0, 0);
        this._bar.BackColor = PixelTheme.Wood;

        this._btnClose.Text = "CLOSE";
        this._btnClose.FaceColor = PixelTheme.Green;
        this._btnClose.TextColor = Color.White;
        this._btnClose.Size = new Size(130, 44);
        this._bar.Controls.Add(this._btnClose);

        this.Controls.Add(this._split);
        this.Controls.Add(this._summary);
        this.Controls.Add(this._bar);
        this.Controls.Add(this._filterPanel);
        this.Controls.Add(this._title);

        this.ResumeLayout(false);
    }
}