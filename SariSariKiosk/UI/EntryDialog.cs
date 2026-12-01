using System.Globalization;

namespace SariSariKiosk.UI;

/// <summary>Small pixel-style popup: customer name / amount / note.</summary>
public class EntryDialog : Form
{
    readonly ComboBox _name = new();
    readonly TextBox _amount = new();
    readonly TextBox _note = new();
    readonly bool _askName, _askAmount;

    public string CustomerName => _name.Text.Trim();
    public decimal Amount { get; private set; }
    public string Note => _note.Text.Trim();

    public EntryDialog(string title, IEnumerable<string> existingNames,
                       bool askName, bool askAmount, bool askNote,
                       string presetName = null)
    {
        _askName = askName; _askAmount = askAmount;
        Text = title;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        StartPosition = FormStartPosition.CenterParent;
        MaximizeBox = MinimizeBox = false;
        BackColor = PixelTheme.Wood;
        ClientSize = new Size(420, 40 + (askName ? 62 : 0) + (askAmount ? 62 : 0) + (askNote ? 62 : 0) + 70);

        int y = 16;
        var title1 = new Label { Text = title, Font = PixelTheme.Pixel(11, FontStyle.Bold), ForeColor = PixelTheme.Yellow, AutoSize = true, Location = new Point(16, y) };
        Controls.Add(title1);
        y += 36;

        if (askName)
        {
            AddLabel("CUSTOMER NAME", ref y);
            _name.DropDownStyle = ComboBoxStyle.DropDown;
            _name.Items.AddRange(existingNames.Cast<object>().ToArray());
            _name.Font = PixelTheme.Pixel(10);
            _name.SetBounds(16, y, 388, 28);
            if (presetName != null) _name.Text = presetName;
            Controls.Add(_name); y += 34;
        }
        if (askAmount)
        {
            AddLabel("AMOUNT (P)", ref y);
            _amount.Font = PixelTheme.Pixel(10);
            _amount.SetBounds(16, y, 388, 28);
            Controls.Add(_amount); y += 34;
        }
        if (askNote)
        {
            AddLabel("NOTE (optional)", ref y);
            _note.Font = PixelTheme.Pixel(10);
            _note.SetBounds(16, y, 388, 28);
            Controls.Add(_note); y += 34;
        }

        var ok = new PixelButton { Text = "OK", FaceColor = PixelTheme.Green, TextColor = Color.White, Location = new Point(16, y + 6), Size = new Size(120, 40) };
        var cancel = new PixelButton { Text = "CANCEL", FaceColor = PixelTheme.Red, TextColor = Color.White, Location = new Point(146, y + 6), Size = new Size(140, 40) };
        ok.Click += (_, _) => Accept();
        cancel.Click += (_, _) => { DialogResult = DialogResult.Cancel; Close(); };
        Controls.Add(ok); Controls.Add(cancel);
        ClientSize = new Size(420, y + 60);
        AcceptButton = null;
        KeyPreview = true;
        KeyDown += (_, e) => { if (e.KeyCode == Keys.Enter) Accept(); if (e.KeyCode == Keys.Escape) Close(); };
    }

    void AddLabel(string text, ref int y)
    {
        Controls.Add(new Label { Text = text, Font = PixelTheme.Pixel(8, FontStyle.Bold), ForeColor = PixelTheme.Paper, AutoSize = true, Location = new Point(16, y) });
        y += 22;
    }

    void Accept()
    {
        if (_askName && CustomerName.Length == 0)
        {
            MessageBox.Show("Please enter the customer name.", Text); return;
        }
        if (_askAmount)
        {
            string t = _amount.Text.Trim().Replace(",", "");
            if (!decimal.TryParse(t, NumberStyles.Number, CultureInfo.CurrentCulture, out var v) &&
                !decimal.TryParse(t, NumberStyles.Number, CultureInfo.InvariantCulture, out v) || v <= 0)
            {
                MessageBox.Show("Please enter a valid amount.", Text); return;
            }
            Amount = v;
        }
        DialogResult = DialogResult.OK;
        Close();
    }
}