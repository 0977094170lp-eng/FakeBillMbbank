using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Runtime.InteropServices;

namespace WebApp.Services;

public class RenderBillService
{
    private readonly IWebHostEnvironment _environment;

    static RenderBillService()
    {
        if (!RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
        {
            AppContext.SetSwitch("System.Drawing.EnableUnixSupport", true);
        }
    }

    public RenderBillService(IWebHostEnvironment environment)
    {
        _environment = environment;
    }

    private static Color RGB(int r, int g, int b) => Color.FromArgb(r, g, b);

    private string GetPath(string relativePath)
    {
        return Path.Combine(_environment.WebRootPath, relativePath);
    }

    private void CanChinhPhai(Graphics g, Bitmap image, float fontSize, float y, Color color, string fontPath, string text, float customX = 98)
    {
        using (PrivateFontCollection pfc = new PrivateFontCollection())
        {
            pfc.AddFontFile(fontPath);
            using (Font font = new Font(pfc.Families[0], fontSize, FontStyle.Regular, GraphicsUnit.Pixel))
            using (Brush brush = new SolidBrush(color))
            {
                SizeF textSize = g.MeasureString(text, font);
                float x = image.Width - textSize.Width - customX;
                g.TextRenderingHint = TextRenderingHint.AntiAlias;
                g.DrawString(text, font, brush, x, y);
            }
        }
    }

    private void CanLeTrai(Graphics g, Bitmap image, float fontSize, float y, Color color, string fontPath, string text, float x_tcb)
    {
        using (PrivateFontCollection pfc = new PrivateFontCollection())
        {
            pfc.AddFontFile(fontPath);
            using (Font font = new Font(pfc.Families[0], fontSize, FontStyle.Regular, GraphicsUnit.Pixel))
            using (Brush brush = new SolidBrush(color))
            {
                g.DrawString(text, font, brush, x_tcb, y);
            }
        }
    }

    private void CanChinhGiua(Graphics g, Bitmap image, float fontSize, float y, Color color, string fontPath, string text)
    {
        using (PrivateFontCollection pfc = new PrivateFontCollection())
        {
            pfc.AddFontFile(fontPath);
            using (Font font = new Font(pfc.Families[0], fontSize, FontStyle.Regular, GraphicsUnit.Pixel))
            using (Brush brush = new SolidBrush(color))
            {
                SizeF textSize = g.MeasureString(text, font);
                float x = (image.Width - textSize.Width) / 2;
                g.DrawString(text, font, brush, x, y);
            }
        }
    }

    private void CanGiua_NganHang(Graphics g, Bitmap image, float y, Color color, string fontPath, string iconBank, string name_bank, float fontSize, float iconOffsetY = 5)
    {
        if (!File.Exists(iconBank))
            return;

        using (Image icon = Image.FromFile(iconBank))
        using (PrivateFontCollection pfc = new PrivateFontCollection())
        {
            pfc.AddFontFile(fontPath);
            using (Font font = new Font(pfc.Families[0], fontSize, FontStyle.Regular, GraphicsUnit.Pixel))
            using (Brush brush = new SolidBrush(color))
            {
                int iconWidth = 47, iconHeight = 47;
                using (Bitmap resizedIcon = new Bitmap(icon, new Size(iconWidth, iconHeight)))
                {
                    SizeF textSize = g.MeasureString(name_bank, font);
                    float totalWidth = iconWidth + 20 + textSize.Width;
                    float x = (image.Width - totalWidth) / 2;
                    float iconY = y - iconHeight + iconOffsetY;

                    g.DrawImage(resizedIcon, x, iconY, iconWidth, iconHeight);
                    g.DrawString(name_bank, font, brush, x + iconWidth + 18, y);
                }
            }
        }
    }

    private void DrawTinHieu(Bitmap image, string iconTinHieu, int x, int y, int targetW, int targetH)
    {
        if (!File.Exists(iconTinHieu))
            return;

        using (var icon = new Bitmap(iconTinHieu))
        {
            float iconRatio = (float)icon.Width / icon.Height;
            float targetRatio = (float)targetW / targetH;

            int newW = targetW;
            int newH = targetH;

            if (iconRatio > targetRatio)
            {
                newH = (int)(targetW / iconRatio);
            }
            else
            {
                newW = (int)(targetH * iconRatio);
            }

            using (var resized = new Bitmap(newW, newH))
            {
                using (Graphics g = Graphics.FromImage(resized))
                {
                    g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                    g.SmoothingMode = SmoothingMode.HighQuality;
                    g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                    g.DrawImage(icon, new Rectangle(0, 0, newW, newH));
                }

                int imageWidth = image.Width;
                int x1 = imageWidth - newW - x;

                using (Graphics g = Graphics.FromImage(image))
                {
                    g.DrawImage(resized, x1, y, newW, newH);
                }
            }
        }
    }

    private void DrawPin(Graphics g, Bitmap image, string iconPath)
    {
        if (!File.Exists(iconPath))
            return;

        using (Bitmap icon = new Bitmap(iconPath))
        using (Bitmap resized = new Bitmap(icon, 63, 41))
        {
            float x = image.Width - resized.Width - 100;
            float y = 42;
            g.DrawImage(resized, x, y, resized.Width, resized.Height);
        }
    }

    private void DrawDynamicsIsland(Graphics g, Bitmap image, string iconDynamicsIslandPath)
    {
        if (!File.Exists(iconDynamicsIslandPath))
            return;

        using (Image icon = Image.FromFile(iconDynamicsIslandPath))
        {
            int newIconWidth = 360;
            int newIconHeight = 151;

            using (Bitmap resizedIcon = new Bitmap(newIconWidth, newIconHeight))
            using (Graphics g2 = Graphics.FromImage(resizedIcon))
            {
                g2.InterpolationMode = InterpolationMode.HighQualityBicubic;
                g2.SmoothingMode = SmoothingMode.HighQuality;
                g2.CompositingQuality = CompositingQuality.HighQuality;
                g2.DrawImage(icon, 0, 0, newIconWidth, newIconHeight);

                int imageWidth = image.Width;
                float x = (imageWidth - newIconWidth) / 2f;
                float y = -10;

                g.DrawImage(resizedIcon, x, y, newIconWidth, newIconHeight);
            }
        }
    }

    private void CanChinhBdsd(Graphics g, Bitmap image, float fontSize, float y, Color color, string fontPath, string text)
    {
        using (Font font = new Font("Arial", fontSize, FontStyle.Regular))
        using (Brush brush = new SolidBrush(color))
        {
            g.DrawString(text, font, brush, 230, y);
        }
    }

    public byte[] Render(Dictionary<string, string> data)
    {
        string tennguoinhan = data.GetValueOrDefault("tennguoinhan", "NGUYEN VAN A");
        string stk = data.GetValueOrDefault("stk", "0987654321");
        string sotienchuyen = data.GetValueOrDefault("sotienchuyen", "50,000,000");
        string nganhangnhan = data.GetValueOrDefault("nganhangnhan", "mbbank");
        string thoigianchuyen = data.GetValueOrDefault("thoigianchuyen", "10:25 - 26/10/2025");
        string thoigiantrendt = data.GetValueOrDefault("thoigiantrendt", "10:25");
        string noidungchuyen = data.GetValueOrDefault("noidungchuyen", "Chuyen tien");
        string stkchinh = data.GetValueOrDefault("stkchinh", "0987654321");
        string soduchinh = data.GetValueOrDefault("soduchinh", "7000000");
        string kieuchuyen = data.GetValueOrDefault("kieuchuyen", "macdinh");
        string tinhieu = "4g";
        string Pin = "100";

        string phoiBank = kieuchuyen == "macdinh" 
            ? GetPath("phoi/bill/mb.jpg") 
            : GetPath("phoi/bill/mb-bdsd.jpg");
        string fontPath = GetPath("fonts/");
        string iconBank = GetPath($"phoi/icon/bank/{nganhangnhan}.png");
        string iconTinHieu = GetPath("phoi/network/dark/wifi-3-vach.png");
        string iconPin = GetPath("phoi/pin/dark/93.png");
        string iconDynamics = GetPath("phoi/dynamics2.png");

        if (!File.Exists(phoiBank))
        {
            throw new FileNotFoundException($"Template not found: {phoiBank}");
        }

        using (Bitmap image = new Bitmap(phoiBank))
        using (Graphics g = Graphics.FromImage(image))
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
            
            DrawDynamicsIsland(g, image, iconDynamics);

            if (!string.IsNullOrEmpty(Pin) && File.Exists(iconPin))
                DrawPin(g, image, iconPin);

            if (tinhieu == "4g")
            {
                var fontFile = Path.Combine(fontPath, "common/San Francisco/SanFranciscoText-Medium.otf");
                if (File.Exists(fontFile))
                    CanChinhPhai(g, image, 28, 48, RGB(39, 39, 39), fontFile, "5G", 171);
            }
            else if (tinhieu == "wifi-3-vach")
                DrawTinHieu(image, iconTinHieu, 170, 42, 44, 44);
            else
                DrawTinHieu(image, iconTinHieu, 165, 49, 52, 30);

            var timeFont = Path.Combine(fontPath, "common/San Francisco/SanFranciscoDisplay-Semibold.otf");
            if (File.Exists(timeFont))
                CanLeTrai(g, image, 40, 44, RGB(0, 1, 2), timeFont, thoigiantrendt, 100);

            if (kieuchuyen != "macdinh")
            {
                string textBdsd = $"TK {stkchinh} | GD: -{sotienchuyen}VND {thoigianchuyen} | SD: {soduchinh}VND | DEN: {tennguoinhan} - {stk} | {noidungchuyen}";
                var interFont = Path.Combine(fontPath, "Inter-Regular.ttf");
                if (File.Exists(interFont))
                    CanChinhBdsd(g, image, 25, 230, RGB(16, 23, 33), interFont, textBdsd);
            }

            var semiboldFont = Path.Combine(fontPath, "common/San Francisco/SanFranciscoDisplay-Semibold.otf");
            if (File.Exists(semiboldFont))
            {
                CanChinhGiua(g, image, 66, 560, RGB(33, 33, 200), semiboldFont, $"{sotienchuyen} VND");
                CanChinhGiua(g, image, 41, 835, RGB(50, 51, 53), semiboldFont, tennguoinhan);
            }

            var helveticaFont = Path.Combine(fontPath, "common/Helvetica/Helvetica.ttf");
            if (File.Exists(helveticaFont))
                CanChinhGiua(g, image, 33, 660, RGB(122, 125, 130), helveticaFont, thoigianchuyen);

            string nameBank = "MBBank (MB) - " + stk;
            var robotoFont = Path.Combine(fontPath, "common/Roboto/Roboto-Regular.ttf");
            if (File.Exists(robotoFont))
            {
                CanGiua_NganHang(g, image, 910, RGB(49, 55, 58), robotoFont, iconBank, nameBank, 28, 32);
                CanChinhGiua(g, image, 27, 970, RGB(49, 55, 58), robotoFont, noidungchuyen);
            }

            using (var ms = new MemoryStream())
            {
                image.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
                return ms.ToArray();
            }
        }
    }
}
