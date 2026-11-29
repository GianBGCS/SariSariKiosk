using System.Drawing.Printing;
using System.Text;
using SariSariKiosk.Models;

namespace SariSariKiosk.UI;

public static class ReceiptBuilder
{
    const int W = 34;

    public static string Build(string storeName, int receiptNo, IEnumerable<CartItem> items,
                               decimal total, decimal cash, decimal change, string note = null)
    {
        var sb = new StringBuilder();
        string line = new string('-', W);
        sb.AppendLine(Center(storeName));
        sb.AppendLine(Center("THANK YOU! COME AGAIN!"));
        sb.AppendLine(line);
        sb.AppendLine($"Receipt #{receiptNo:D4}");
        sb.AppendLine(DateTime.Now.ToString("MMM dd, yyyy  hh:mm tt"));
        sb.AppendLine(line);
        foreach (var i in items)
        {
            sb.AppendLine(Trunc(i.Name, W));
            sb.AppendLine(Two($"  {i.Qty} x {i.Price:N2}", i.Total.ToString("N2")));
        }
        sb.AppendLine(line);
        sb.AppendLine(Two("TOTAL", total.ToString("N2")));
        if (note != null)
        {
            sb.AppendLine(Two("PAYMENT", "CREDIT"));
            sb.AppendLine(note);
        }
        else
        {
            sb.AppendLine(Two("CASH", cash.ToString("N2")));
            sb.AppendLine(Two("CHANGE", change.ToString("N2")));
        }
        sb.AppendLine(line);
        sb.AppendLine(Center($"{items.Sum(x => x.Qty)} item(s)"));
        return sb.ToString();
    }

    static string Center(string s) => s.Length >= W ? s : new string(' ', (W - s.Length) / 2) + s;
    static string Trunc(string s, int n) => s.Length <= n ? s : s[..n];
    static string Two(string l, string r) => l + new string(' ', Math.Max(1, W - l.Length - r.Length)) + r;
}

public class ReceiptForm : Form
{
    readonly string _text;

    public ReceiptForm(string receiptText)
    {
        _text = receiptText;
        Text = "Receipt";
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = MinimizeBox = false;
        BackColor = PixelTheme.Wood;
        ClientSize = new Size(420, 640);

        var paper = new Panel { BackColor = PixelTheme.Paper, Location = new Point(20, 20), Size = new Size(380, 530), BorderStyle = BorderStyle.FixedSingle };
        var lbl = new Label
        {
            Text = receiptText,
            Font = new Font("Consolas", 10.5f, FontStyle.Bold),
            ForeColor = PixelTheme.Ink,
            AutoSize = false,
            Dock = DockStyle.Fill,
            Padding = new Padding(8, 10, 8, 8)
        };
        paper.Controls.Add(lbl);
        Controls.Add(paper);

        var print = new PixelButton { Text = "PRINT", FaceColor = PixelTheme.Blue, TextColor = Color.White, Location = new Point(20, 575), Size = new Size(170, 46) };
        var close = new PixelButton { Text = "CLOSE", FaceColor = PixelTheme.Green, TextColor = Color.White, Location = new Point(230, 575), Size = new Size(170, 46) };
        print.Click += (_, _) => Print();
        close.Click += (_, _) => Close();
        Controls.Add(print); Controls.Add(close);
    }

    void Print()
    {
        try
        {
            var doc = new PrintDocument();
            doc.PrintPage += (_, e) =>
            {
                using var f = new Font("Consolas", 9f);
                e.Graphics.DrawString(_text, f, Brushes.Black, 10, 10);
            };
            doc.Print();
        }
        catch (Exception ex) { MessageBox.Show("Cannot print:\n" + ex.Message); }
    }
}