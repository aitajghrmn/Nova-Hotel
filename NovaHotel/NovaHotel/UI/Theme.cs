using System.Drawing;
using System.Drawing.Drawing2D;

namespace NovaHotel.UI
{
    public static class Theme
    {
        public static readonly Color SidebarTop = Color.FromArgb(57, 49, 112);
        public static readonly Color SidebarBottom = Color.FromArgb(46, 40, 92);
        public static readonly Color Accent = Color.FromArgb(94, 82, 204);
        public static readonly Color Button = Color.FromArgb(72, 61, 160);
        public static readonly Color Background = Color.FromArgb(246, 245, 252);
        public static readonly Color Bar = Color.FromArgb(228, 225, 246);
        public static readonly Color Border = Color.FromArgb(218, 216, 236);
        public static readonly Color HeaderBack = Color.FromArgb(242, 241, 250);
        public static readonly Color Selection = Color.FromArgb(207, 204, 250);
        public static readonly Color Text = Color.FromArgb(31, 29, 66);
        public static readonly Color Muted = Color.FromArgb(120, 118, 150);
        public static readonly Color GreenBack = Color.FromArgb(207, 243, 220);
        public static readonly Color GreenText = Color.FromArgb(22, 130, 68);
        public static readonly Color RedBack = Color.FromArgb(252, 217, 217);
        public static readonly Color RedText = Color.FromArgb(197, 45, 45);

        public static Font Font(float size)
        {
            return new Font("Segoe UI", size, FontStyle.Regular, GraphicsUnit.Pixel);
        }

        public static Font Bold(float size)
        {
            return new Font("Segoe UI", size, FontStyle.Bold, GraphicsUnit.Pixel);
        }

        public static GraphicsPath Rounded(Rectangle bounds, int radius)
        {
            int d = radius * 2;
            GraphicsPath path = new GraphicsPath();
            path.AddArc(bounds.X, bounds.Y, d, d, 180, 90);
            path.AddArc(bounds.Right - d, bounds.Y, d, d, 270, 90);
            path.AddArc(bounds.Right - d, bounds.Bottom - d, d, d, 0, 90);
            path.AddArc(bounds.X, bounds.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }
    }
}
