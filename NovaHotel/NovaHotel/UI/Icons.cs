using System.Drawing;
using System.Drawing.Drawing2D;

namespace NovaHotel.UI
{
    public enum IconKind
    {
        Bed,
        Calendar,
        Users,
        Door,
        Chart,
        Search,
        Clock
    }

    public static class Icons
    {
        public static void Draw(Graphics g, IconKind kind, Rectangle r, Color color)
        {
            GraphicsState state = g.Save();
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TranslateTransform(r.X, r.Y);
            g.ScaleTransform(r.Width / 24f, r.Height / 24f);

            using (SolidBrush brush = new SolidBrush(color))
            using (Pen pen = new Pen(color, 2.2f))
            {
                switch (kind)
                {
                    case IconKind.Bed:
                        g.FillRectangle(brush, 1, 5, 3, 16);
                        g.FillRectangle(brush, 1, 14, 22, 4);
                        g.FillRectangle(brush, 20, 14, 3, 7);
                        g.FillEllipse(brush, 5, 7, 6, 6);
                        g.FillRectangle(brush, 12, 8, 11, 5);
                        break;
                    case IconKind.Calendar:
                        g.DrawRectangle(pen, 3, 4, 18, 17);
                        g.FillRectangle(brush, 3, 4, 18, 5);
                        g.FillRectangle(brush, 7, 1, 2, 5);
                        g.FillRectangle(brush, 15, 1, 2, 5);
                        for (int row = 0; row < 2; row++)
                        {
                            for (int col = 0; col < 3; col++)
                            {
                                g.FillRectangle(brush, 6 + col * 5, 12 + row * 4, 2, 2);
                            }
                        }
                        break;
                    case IconKind.Users:
                        g.FillEllipse(brush, 5, 3, 8, 8);
                        g.FillPie(brush, 1, 13, 16, 16, 180, 180);
                        g.FillEllipse(brush, 15, 6, 6, 6);
                        g.FillPie(brush, 13, 14, 11, 13, 180, 180);
                        break;
                    case IconKind.Door:
                        g.DrawRectangle(pen, 9, 2, 12, 20);
                        g.FillEllipse(brush, 11, 11, 3, 3);
                        g.DrawLine(pen, 1, 17, 8, 17);
                        g.DrawLine(pen, 5, 14, 8, 17);
                        g.DrawLine(pen, 5, 20, 8, 17);
                        break;
                    case IconKind.Chart:
                        g.FillRectangle(brush, 3, 13, 4, 9);
                        g.FillRectangle(brush, 10, 8, 4, 14);
                        g.FillRectangle(brush, 17, 3, 4, 19);
                        break;
                    case IconKind.Search:
                        g.DrawEllipse(pen, 3, 3, 13, 13);
                        g.DrawLine(pen, 15, 15, 21, 21);
                        break;
                    case IconKind.Clock:
                        g.DrawEllipse(pen, 3, 3, 18, 18);
                        g.DrawLine(pen, 12, 7, 12, 12);
                        g.DrawLine(pen, 12, 12, 16, 14);
                        break;
                }
            }

            g.Restore(state);
        }

        public static void DrawLogo(Graphics g, Rectangle r, Color roof, Color bed)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;

            using (Pen pen = new Pen(roof, r.Width / 14f))
            {
                pen.StartCap = LineCap.Round;
                pen.EndCap = LineCap.Round;
                g.DrawLines(pen, new[]
                {
                    new Point(r.X + 2, r.Y + r.Height * 45 / 100),
                    new Point(r.X + r.Width / 2, r.Y + 3),
                    new Point(r.Right - 2, r.Y + r.Height * 45 / 100)
                });
            }

            Rectangle bedArea = new Rectangle(r.X + r.Width / 6, r.Y + r.Height * 36 / 100, r.Width * 2 / 3, r.Height * 2 / 3);
            Draw(g, IconKind.Bed, bedArea, bed);
        }

        public static Icon AppIcon()
        {
            using (Bitmap bitmap = new Bitmap(32, 32))
            {
                using (Graphics g = Graphics.FromImage(bitmap))
                {
                    DrawLogo(g, new Rectangle(0, 0, 32, 32), Color.FromArgb(230, 110, 60), Theme.Button);
                }

                return Icon.FromHandle(bitmap.GetHicon());
            }
        }
    }
}
