using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace NovaHotel.UI
{
    public class CardPanel : Panel
    {
        public int Radius { get; set; }
        public Color Fill { get; set; }

        public CardPanel()
        {
            Radius = 8;
            Fill = Color.White;
            DoubleBuffered = true;
            BackColor = Color.White;
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            e.Graphics.Clear(Parent == null ? Theme.Background : Parent.BackColor);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            using (GraphicsPath path = Theme.Rounded(new Rectangle(0, 0, Width - 1, Height - 1), Radius))
            using (SolidBrush brush = new SolidBrush(Fill))
            using (Pen pen = new Pen(Theme.Border))
            {
                e.Graphics.FillPath(brush, path);
                e.Graphics.DrawPath(pen, path);
            }
        }
    }

    public class FlatRoundButton : Button
    {
        public Color Fill { get; set; }
        public IconKind? Icon { get; set; }

        public FlatRoundButton()
        {
            Fill = Theme.Button;
            ForeColor = Color.White;
            Font = Theme.Font(13);
            Cursor = Cursors.Hand;
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.Clear(Parent == null ? Color.White : Parent.BackColor);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            using (GraphicsPath path = Theme.Rounded(new Rectangle(0, 0, Width - 1, Height - 1), 6))
            using (SolidBrush brush = new SolidBrush(Fill))
            {
                e.Graphics.FillPath(brush, path);
            }

            Size size = TextRenderer.MeasureText(Text, Font);
            int iconSpace = Icon.HasValue ? 26 : 0;
            int x = (Width - size.Width - iconSpace) / 2;

            if (Icon.HasValue)
            {
                Icons.Draw(e.Graphics, Icon.Value, new Rectangle(x, (Height - 18) / 2, 18, 18), ForeColor);
            }

            TextRenderer.DrawText(e.Graphics, Text, Font, new Point(x + iconSpace, (Height - size.Height) / 2), ForeColor);

            if (Focused && ShowFocusCues)
            {
                ControlPaint.DrawFocusRectangle(e.Graphics, new Rectangle(4, 4, Width - 8, Height - 8));
            }
        }
    }

    public class NavButton : Control
    {
        private bool active;
        private bool hover;
        private readonly IconKind icon;

        public NavButton(string text, IconKind kind)
        {
            Text = text;
            icon = kind;
            Font = Theme.Font(13);
            Cursor = Cursors.Hand;
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
        }

        public bool Active
        {
            get { return active; }
            set
            {
                active = value;
                Invalidate();
            }
        }

        protected override void OnMouseEnter(System.EventArgs e)
        {
            hover = true;
            Invalidate();
            base.OnMouseEnter(e);
        }

        protected override void OnMouseLeave(System.EventArgs e)
        {
            hover = false;
            Invalidate();
            base.OnMouseLeave(e);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            if (active || hover)
            {
                Color fill = active ? Theme.Accent : Color.FromArgb(40, 255, 255, 255);

                using (GraphicsPath path = Theme.Rounded(new Rectangle(0, 0, Width - 1, Height - 1), 7))
                using (SolidBrush brush = new SolidBrush(fill))
                {
                    e.Graphics.FillPath(brush, path);
                }
            }

            Icons.Draw(e.Graphics, icon, new Rectangle(16, (Height - 22) / 2, 22, 22), Color.White);
            TextRenderer.DrawText(e.Graphics, Text, Font, new Rectangle(52, 0, Width - 52, Height), Color.White, TextFormatFlags.VerticalCenter | TextFormatFlags.Left);
        }
    }

    public class IconBox : Control
    {
        private readonly IconKind icon;

        public IconBox(IconKind kind)
        {
            icon = kind;
            SetStyle(ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Icons.Draw(e.Graphics, icon, new Rectangle(0, 0, Width, Height), Theme.Text);
        }
    }
}
