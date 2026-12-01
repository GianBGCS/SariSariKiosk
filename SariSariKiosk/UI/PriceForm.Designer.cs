namespace SariSariKiosk.UI;

partial class PriceForm
{
    private System.ComponentModel.IContainer components = null;

    private Label _title;
    private DataGridView _grid;
    private FlowLayoutPanel _bar;
    private PixelButton _btnAdd;
    private PixelButton _btnDelete;
    private PixelButton _btnImage;
    private PixelButton _btnSave;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        this._title = new Label();
        this._grid = new DataGridView();
        this._bar = new FlowLayoutPanel();
        this._btnAdd = new PixelButton();
        this._btnDelete = new PixelButton();
        this._btnImage = new PixelButton();
        this._btnSave = new PixelButton();

        this.SuspendLayout();

        this.Text = "Product List / Prices";
        this.StartPosition = FormStartPosition.CenterParent;
        this.Size = new Size(760, 600);
        this.MinimumSize = new Size(640, 480);
        this.BackColor = PixelTheme.Wood;

        this._title.Text = "EDIT PRICES";
        this._title.Dock = DockStyle.Top;
        this._title.Height = 50;
        this._title.Font = PixelTheme.Pixel(13, FontStyle.Bold);
        this._title.ForeColor = PixelTheme.Yellow;
        this._title.Padding = new Padding(14, 14, 0, 0);

        this._grid.Dock = DockStyle.Fill;
        this._grid.BackgroundColor = PixelTheme.Paper;
        this._grid.BorderStyle = BorderStyle.None;
        this._grid.AutoGenerateColumns = false;
        this._grid.AllowUserToAddRows = false;
        this._grid.RowHeadersVisible = false;
        this._grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        this._grid.Font = new Font("Consolas", 11f, FontStyle.Bold);
        this._grid.ColumnHeadersDefaultCellStyle.BackColor = PixelTheme.WoodDark;
        this._grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        this._grid.EnableHeadersVisualStyles = false;
        this._grid.RowTemplate.Height = 32;
        this._grid.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = "Name",
            HeaderText = "PRODUCT",
            Width = 300
        });
        this._grid.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = "Price",
            HeaderText = "PRICE (P)",
            Width = 140,
            DefaultCellStyle = { Format = "N2", Alignment = DataGridViewContentAlignment.MiddleRight }
        });
        this._grid.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = "ImageFile",
            HeaderText = "IMAGE",
            AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
            ReadOnly = true
        });

        this._bar.Dock = DockStyle.Bottom;
        this._bar.Height = 66;
        this._bar.Padding = new Padding(10, 10, 0, 0);
        this._bar.BackColor = PixelTheme.Wood;

        this._btnAdd.Text = "+ NEW";
        this._btnAdd.FaceColor = PixelTheme.Blue;
        this._btnAdd.TextColor = Color.White;
        this._btnAdd.Size = new Size(120, 44);

        this._btnDelete.Text = "- DELETE";
        this._btnDelete.FaceColor = PixelTheme.Red;
        this._btnDelete.TextColor = Color.White;
        this._btnDelete.Size = new Size(130, 44);

        this._btnImage.Text = "IMAGE";
        this._btnImage.FaceColor = PixelTheme.Yellow;
        this._btnImage.Size = new Size(140, 44);

        this._btnSave.Text = "SAVE";
        this._btnSave.FaceColor = PixelTheme.Green;
        this._btnSave.TextColor = Color.White;
        this._btnSave.Size = new Size(120, 44);

        this._bar.Controls.Add(this._btnAdd);
        this._bar.Controls.Add(this._btnDelete);
        this._bar.Controls.Add(this._btnImage);
        this._bar.Controls.Add(this._btnSave);

        this.Controls.Add(this._grid);
        this.Controls.Add(this._bar);
        this.Controls.Add(this._title);

        this.ResumeLayout(false);
    }
}