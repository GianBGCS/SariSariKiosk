using System.ComponentModel;
using SariSariKiosk.Data;
using SariSariKiosk.Models;

namespace SariSariKiosk.UI;

/// <summary>Change prices / add / remove items in the product list.</summary>
public class PriceForm : Form
{
    readonly DataStore _store;
    readonly BindingList<Product> _list;
    readonly DataGridView _grid = new();

    public PriceForm(DataStore store)
    {
        _store = store;
        _list = new BindingList<Product>(store.Products.Select(p => new Product
        { Id = p.Id, Name = p.Name, Price = p.Price, ImageFile = p.ImageFile }).ToList());

        Text = "Product List / Prices";
        StartPosition = FormStartPosition.CenterParent;
        Size = new Size(760, 600);
        MinimumSize = new Size(640, 480);
        BackColor = PixelTheme.Wood;

        var title = new Label
        {
            Text = "EDIT PRICES",
            Dock = DockStyle.Top,
            Height = 50,
            Font = PixelTheme.Pixel(13, FontStyle.Bold),
            ForeColor = PixelTheme.Yellow,
            Padding = new Padding(14, 14, 0, 0)
        };

        _grid.Dock = DockStyle.Fill;
        _grid.BackgroundColor = PixelTheme.Paper;
        _grid.BorderStyle = BorderStyle.None;
        _grid.AutoGenerateColumns = false;
        _grid.AllowUserToAddRows = false;
        _grid.RowHeadersVisible = false;
        _grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        _grid.Font = new Font("Consolas", 11f, FontStyle.Bold);
        _grid.ColumnHeadersDefaultCellStyle.BackColor = PixelTheme.WoodDark;
        _grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        _grid.EnableHeadersVisualStyles = false;
        _grid.RowTemplate.Height = 32;
        _grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Name", HeaderText = "PRODUCT", Width = 300 });
        _grid.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = "Price",
            HeaderText = "PRICE (P)",
            Width = 140,
            DefaultCellStyle = { Format = "N2", Alignment = DataGridViewContentAlignment.MiddleRight }
        });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "ImageFile", HeaderText = "IMAGE", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill, ReadOnly = true });
        _grid.DataSource = _list;
        _grid.DataError += (_, e) => { e.ThrowException = false; MessageBox.Show("Please enter a valid number for the price."); };

        var bar = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 66, Padding = new Padding(10, 10, 0, 0), BackColor = PixelTheme.Wood };
        var add = new PixelButton { Text = "+ NEW", FaceColor = PixelTheme.Blue, TextColor = Color.White, Size = new Size(120, 44) };
        var del = new PixelButton { Text = "- DELETE", FaceColor = PixelTheme.Red, TextColor = Color.White, Size = new Size(130, 44) };
        var pic = new PixelButton { Text = "IMAGE", FaceColor = PixelTheme.Yellow, Size = new Size(140, 44) };
        var save = new PixelButton { Text = "SAVE", FaceColor = PixelTheme.Green, TextColor = Color.White, Size = new Size(120, 44) };
        add.Click += (_, _) => { _list.Add(new Product()); _grid.CurrentCell = _grid.Rows[^1].Cells[0]; _grid.BeginEdit(true); };
        del.Click += (_, _) =>
        {
            if (_grid.CurrentRow == null) return;
            if (MessageBox.Show("Remove this item?", "Remove", MessageBoxButtons.YesNo) == DialogResult.Yes)
                _list.RemoveAt(_grid.CurrentRow.Index);
        };
        pic.Click += (_, _) => PickImage();
        save.Click += (_, _) => Save();
        bar.Controls.AddRange(new Control[] { add, del, pic, save });

        Controls.Add(_grid);
        Controls.Add(bar);
        Controls.Add(title);
    }

    void PickImage()
    {
        if (_grid.CurrentRow == null) return;
        using var dlg = new OpenFileDialog { Filter = "Image|*.png;*.jpg;*.jpeg;*.bmp;*.gif" };
        if (dlg.ShowDialog() != DialogResult.OK) return;
        Directory.CreateDirectory(DataStore.ImagesDir);
        string dest = Path.Combine(DataStore.ImagesDir, Guid.NewGuid().ToString("N") + Path.GetExtension(dlg.FileName));
        File.Copy(dlg.FileName, dest, true);
        _list[_grid.CurrentRow.Index].ImageFile = dest;
        _grid.Refresh();
    }

    void Save()
    {
        _grid.EndEdit();
        if (_list.Any(p => string.IsNullOrWhiteSpace(p.Name)))
        {
            MessageBox.Show("An item has no name."); return;
        }
        _store.Products = _list.ToList();
        _store.Save();
        DialogResult = DialogResult.OK;
        Close();
    }
}