using System.Drawing.Drawing2D;
using System.Drawing.Text;

namespace SariSariKiosk.UI;

public static class PixelTheme
{
    public static readonly Color Sky      = Color.FromArgb(120, 200, 240);
    public static readonly Color Wood     = Color.FromArgb(166, 108, 56);
    public static readonly Color WoodLite = Color.FromArgb(205, 150, 88);
    public static readonly Color WoodDark = Color.FromArgb(94, 58, 30);
    public static readonly Color Paper    = Color.FromArgb(255, 246, 214);
    public static readonly Color Ink      = Color.FromArgb(40, 26, 18);
    public static readonly Color Red      = Color.FromArgb(214, 48, 49);
    public static readonly Color Yellow   = Color.FromArgb(255, 205, 50);
    public static readonly Color Green    = Color.FromArgb(70, 150, 70);
    public static readonly Color Blue     = Color.FromArgb(50, 110, 200);
    public static readonly Color LcdBg    = Color.FromArgb(150, 190, 120);
    public static readonly Color LcdInk   = Color.FromArgb(30, 50, 25);

    static PrivateFontCollection _pfc;
    static string _family;

    /// <summary>
    /// Uses Assets\fonts\PressStart2P-Regular.ttf if you drop it in (free from Google Fonts),
    /// otherwise falls back to Consolas so the app always runs.
    /// </summary>
    public static Font Pixel(float size, FontStyle style = FontStyle.Regular)
    {
        if (_family == null)
        {
            _family = "Consolas";
            try
            {
                string path = Path.Combine(AppContext.BaseDirectory, "Assets", "fonts", "PressStart2P-Regular.ttf");
                if (File.Exists(path))
                {
                    _pfc = new PrivateFontCollection();
                    _pfc.AddFontFile(path);
                    _family = _pfc.Families[0].Name;
                }
            }
            catch { _family = "Consolas"; }
        }
        bool real = _family != "Consolas";
        return new Font(_family, real ? size * 0.8f : size + 1, real ? FontStyle.Regular : style | FontStyle.Bold);
    }

    public static void Crisp(Graphics g)
    {
        g.SmoothingMode = SmoothingMode.None;
        g.InterpolationMode = InterpolationMode.NearestNeighbor;
        g.PixelOffsetMode = PixelOffsetMode.Half;
        g.TextRenderingHint = TextRenderingHint.SingleBitPerPixelGridFit;
    }

    /// <summary>Chunky pixel-style box: dark outline, light top edge, dark bottom edge.</summary>
    public static void Box(Graphics g, Rectangle r, Color fill, int bevel = 4, bool pressed = false)
    {
        using var ink = new SolidBrush(Ink);
        g.FillRectangle(ink, r);
        var inner = Rectangle.Inflate(r, -3, -3);
        using var f = new SolidBrush(fill);
        g.FillRectangle(f, inner);
        using var hi = new SolidBrush(Lighten(fill, 0.35f));
        using var lo = new SolidBrush(Darken(fill, 0.30f));
        if (!pressed)
        {
            g.FillRectangle(hi, inner.X, inner.Y, inner.Width, bevel / 2);
            g.FillRectangle(hi, inner.X, inner.Y, bevel / 2, inner.Height);
            g.FillRectangle(lo, inner.X, inner.Bottom - bevel, inner.Width, bevel);
            g.FillRectangle(lo, inner.Right - bevel / 2, inner.Y, bevel / 2, inner.Height);
        }
        else
        {
            g.FillRectangle(lo, inner.X, inner.Y, inner.Width, bevel / 2);
            g.FillRectangle(lo, inner.X, inner.Y, bevel / 2, inner.Height);
        }
    }

    public static Color Lighten(Color c, float f) =>
        Color.FromArgb(c.A, (int)(c.R + (255 - c.R) * f), (int)(c.G + (255 - c.G) * f), (int)(c.B + (255 - c.B) * f));
    public static Color Darken(Color c, float f) =>
        Color.FromArgb(c.A, (int)(c.R * (1 - f)), (int)(c.G * (1 - f)), (int)(c.B * (1 - f)));

    public static string Peso(decimal v) => "P" + v.ToString("N2");
}

/// <summary>Loads product sprites without locking the files.</summary>
public static class ImageCache
{
    static readonly Dictionary<string, Image> _cache = new();

    public static Image Get(string file)
    {
        if (string.IsNullOrWhiteSpace(file)) return null;
        if (_cache.TryGetValue(file, out var img)) return img;
        try
        {
            string path = Path.IsPathRooted(file)
                ? file
                : Path.Combine(AppContext.BaseDirectory, "Assets", "products", file);
            if (!File.Exists(path)) return null;
            using var fs = File.OpenRead(path);
            using var ms = new MemoryStream();
            fs.CopyTo(ms);
            img = new Bitmap(ms);
            _cache[file] = img;
            return img;
        }
        catch { return null; }
    }
}

public class PixelButton : Control
{
    bool _hover, _down;
    public Color FaceColor { get; set; } = PixelTheme.Yellow;
    public Color TextColor { get; set; } = PixelTheme.Ink;

    public PixelButton()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw |
                 ControlStyles.Selectable | ControlStyles.StandardClick, true);
        Font = PixelTheme.Pixel(9, FontStyle.Bold);
        Cursor = Cursors.Hand;
        Size = new Size(120, 44);
        TabStop = false;
    }

    protected override void OnMouseEnter(EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }
    protected override void OnMouseLeave(EventArgs e) { _hover = false; _down = false; Invalidate(); base.OnMouseLeave(e); }
    protected override void OnMouseDown(MouseEventArgs e) { _down = true; Invalidate(); base.OnMouseDown(e); }
    protected override void OnMouseUp(MouseEventArgs e) { _down = false; Invalidate(); base.OnMouseUp(e); }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        PixelTheme.Crisp(g);
        g.Clear(Parent?.BackColor ?? Color.Transparent);
        var fill = _hover ? PixelTheme.Lighten(FaceColor, 0.15f) : FaceColor;
        var r = new Rectangle(0, 0, Width, Height);
        if (_down) r = new Rectangle(0, 3, Width, Height - 3);
        PixelTheme.Box(g, r, fill, 6, _down);
        using var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
        using var b = new SolidBrush(TextColor);
        var tr = new Rectangle(r.X + 4, r.Y + 2, r.Width - 8, r.Height - 8);
        g.DrawString(Text, Font, b, tr, sf);
    }
}

/// <summary>Panel with a thick pixel border and optional title tab.</summary>
public class PixelPanel : Panel
{
    public Color Face { get; set; } = PixelTheme.Wood;
    public string Title { get; set; } = "";

    public PixelPanel()
    {
        DoubleBuffered = true;
        SetStyle(ControlStyles.ResizeRedraw, true);
        Padding = new Padding(10);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        PixelTheme.Crisp(g);
        PixelTheme.Box(g, new Rectangle(0, 0, Width, Height), Face, 6);
        if (!string.IsNullOrEmpty(Title))
        {
            using var f = PixelTheme.Pixel(10, FontStyle.Bold);
            using var b = new SolidBrush(PixelTheme.Paper);
            using var sh = new SolidBrush(PixelTheme.Ink);
            g.DrawString(Title, f, sh, 14, 12);
            g.DrawString(Title, f, b, 12, 10);
        }
    }
}

/// <summary>Product card on the shelf: sprite, name and price tag.</summary>
public class ProductTile : Control
{
    public Models.Product Product { get; }
    bool _hover, _down;

    public ProductTile(Models.Product p)
    {
        Product = p;
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.StandardClick, true);
        Size = new Size(112, 142);
        Margin = new Padding(4);
        Cursor = Cursors.Hand;
    }

    protected override void OnMouseEnter(EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }
    protected override void OnMouseLeave(EventArgs e) { _hover = false; _down = false; Invalidate(); base.OnMouseLeave(e); }
    protected override void OnMouseDown(MouseEventArgs e) { _down = true; Invalidate(); base.OnMouseDown(e); }
    protected override void OnMouseUp(MouseEventArgs e) { _down = false; Invalidate(); base.OnMouseUp(e); }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        PixelTheme.Crisp(g);
        g.Clear(Parent?.BackColor ?? Color.Transparent);
        int dy = _down ? 3 : 0;
        var card = new Rectangle(0, dy, Width, Height - dy);
        PixelTheme.Box(g, card, _hover ? PixelTheme.Paper : Color.FromArgb(240, 228, 190), 6, _down);

        // sprite
        var img = ImageCache.Get(Product.ImageFile);
        var area = new Rectangle(10, 10 + dy, Width - 20, 76);
        if (img != null)
        {
            float s = Math.Min((float)area.Width / img.Width, (float)area.Height / img.Height);
            int w = (int)(img.Width * s), h = (int)(img.Height * s);
            g.DrawImage(img, area.X + (area.Width - w) / 2, area.Y + (area.Height - h) / 2, w, h);
        }
        else
        {
            using var f = PixelTheme.Pixel(18, FontStyle.Bold);
            using var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
            g.DrawString("?", f, Brushes.Gray, area, sf);
        }

        // name
        using var nf = PixelTheme.Pixel(7, FontStyle.Bold);
        using var ink = new SolidBrush(PixelTheme.Ink);
        using var nsf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center, Trimming = StringTrimming.EllipsisWord };
        g.DrawString(Product.Name, nf, ink, new Rectangle(6, 88 + dy, Width - 12, 26), nsf);

        // price tag
        var tag = new Rectangle(14, Height - 26 + dy, Width - 28, 20);
        PixelTheme.Box(g, tag, PixelTheme.Red, 2);
        using var pf = PixelTheme.Pixel(8, FontStyle.Bold);
        using var sf2 = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
        g.DrawString(PixelTheme.Peso(Product.Price), pf, Brushes.White, tag, sf2);
    }
}

/// <summary>Green LCD screen of the "automated computer".</summary>
public class LcdPanel : Control
{
    string _total = "0.00", _cash = "0.00", _change = "0.00", _status = "";
    public LcdPanel()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer, true);
    }

    public void SetValues(decimal total, decimal cash)
    {
        _total = total.ToString("N2");
        _cash = cash.ToString("N2");
        decimal diff = cash - total;
        if (total == 0) { _change = "0.00"; _status = ""; }
        else if (diff >= 0) { _change = diff.ToString("N2"); _status = "SUKLI"; }
        else { _change = (-diff).ToString("N2"); _status = "KULANG"; }
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        PixelTheme.Crisp(g);
        g.Clear(Parent?.BackColor ?? Color.Transparent);
        PixelTheme.Box(g, new Rectangle(0, 0, Width, Height), PixelTheme.LcdBg, 4, true);

        using var small = PixelTheme.Pixel(7, FontStyle.Bold);
        using var big = PixelTheme.Pixel(13, FontStyle.Bold);
        using var ink = new SolidBrush(PixelTheme.LcdInk);
        using var right = new StringFormat { Alignment = StringAlignment.Far, LineAlignment = StringAlignment.Center };
        using var left = new StringFormat { Alignment = StringAlignment.Near, LineAlignment = StringAlignment.Center };

        int rowH = (Height - 12) / 3;
        void Row(int i, string label, string value)
        {
            var r = new Rectangle(10, 6 + i * rowH, Width - 20, rowH);
            g.DrawString(label, small, ink, r, left);
            g.DrawString(value, big, ink, r, right);
        }
        Row(0, "TOTAL", _total);
        Row(1, "BAYAD", _cash);
        Row(2, string.IsNullOrEmpty(_status) ? "SUKLI" : _status, _change);
    }
}

/// <summary>Sari-sari store front: striped awning + wooden sign.</summary>
public class StoreHeader : Panel
{
    public string StoreName { get; set; } = "TINDAHAN";
    public StoreHeader() { DoubleBuffered = true; SetStyle(ControlStyles.ResizeRedraw, true); }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        PixelTheme.Crisp(g);
        g.Clear(PixelTheme.Sky);

        // awning
        int stripe = 44, awH = 46;
        for (int x = 0, i = 0; x < Width; x += stripe, i++)
        {
            using var b = new SolidBrush(i % 2 == 0 ? PixelTheme.Red : Color.White);
            g.FillRectangle(b, x, 0, stripe, awH);
            // scalloped bottom made of pixel steps
            using var b2 = new SolidBrush(i % 2 == 0 ? PixelTheme.Red : Color.White);
            g.FillRectangle(b2, x + 6, awH, stripe - 12, 6);
            g.FillRectangle(b2, x + 12, awH + 6, stripe - 24, 6);
        }
        using var ink = new SolidBrush(PixelTheme.Ink);
        g.FillRectangle(ink, 0, awH - 3, Width, 3);

        // sign board
        var sign = new Rectangle(16, awH + 14, Math.Max(300, Width / 2 - 20), Height - awH - 22);
        PixelTheme.Box(g, sign, PixelTheme.Wood, 6);
        using var f = PixelTheme.Pixel(18, FontStyle.Bold);
        using var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
        var shadow = sign; shadow.Offset(3, 3);
        using var sh = new SolidBrush(PixelTheme.WoodDark);
        g.DrawString(StoreName, f, sh, shadow, sf);
        using var y = new SolidBrush(PixelTheme.Yellow);
        g.DrawString(StoreName, f, y, sign, sf);
    }
}
