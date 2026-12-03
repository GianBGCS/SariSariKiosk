using System.ComponentModel;
using SariSariKiosk.Data;
using SariSariKiosk.Models;

namespace SariSariKiosk.UI;

public partial class PriceForm : Form
{
    readonly DataStore _store;
    BindingList<Product> _list;

    public PriceForm() : this(new DataStore()) { }

    public PriceForm(DataStore store)
    {
        _store = store;
        InitializeComponent();
        if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;

        _list = new BindingList<Product>(store.Products.Select(p => new Product
        {
            Id = p.Id,
            Name = p.Name,
            Price = p.Price,
            ImageFile = p.ImageFile
        }).ToList());

        _grid.DataSource = _list;
        _grid.DataError += (_, e) =>
        {
            e.ThrowException = false;
            MessageBox.Show("Please enter a valid number for the price.");
        };

        _btnAdd.Click += (_, _) => { _list.Add(new Product()); _grid.CurrentCell = _grid.Rows[^1].Cells[0]; _grid.BeginEdit(true); };
        _btnDelete.Click += (_, _) => DeleteCurrent();
        _btnImage.Click += (_, _) => PickImage();
        _btnSave.Click += (_, _) => Save();
    }

    void DeleteCurrent()
    {
        if (_grid.CurrentRow == null) return;
        if (MessageBox.Show("Remove this item?", "Remove", MessageBoxButtons.YesNo) == DialogResult.Yes)
            _list.RemoveAt(_grid.CurrentRow.Index);
    }

    void PickImage()
    {
        if (_grid.CurrentRow == null) return;
        using var dlg = new OpenFileDialog { Filter = "Image|*.png;*.jpg;*.jpeg;*.bmp;*.gif" };
        if (dlg.ShowDialog() != DialogResult.OK) return;
        Directory.CreateDirectory(DataStore.ImagesDir);
        string dest = Path.Combine(DataStore.ImagesDir,
            Guid.NewGuid().ToString("N") + Path.GetExtension(dlg.FileName));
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
        if (_list.Any(p => p.Price <= 0))
        {
            MessageBox.Show("Every item needs a price greater than zero."); return;
        }
        _store.Products = _list.ToList();
        _store.Save();
        DialogResult = DialogResult.OK;
        Close();
    }
}