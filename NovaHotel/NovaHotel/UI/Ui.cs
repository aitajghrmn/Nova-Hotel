using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace NovaHotel.UI
{
    public static class Ui
    {
        private const int CueBannerMessage = 0x1501;

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern IntPtr SendMessage(IntPtr handle, int message, IntPtr wParam, string lParam);

        public static Label Label(string text, Font font, int x, int y)
        {
            return new Label
            {
                Text = text,
                Font = font,
                ForeColor = Theme.Text,
                BackColor = Color.Transparent,
                AutoSize = true,
                Location = new Point(x, y)
            };
        }

        public static TextBox SearchBox(Control parent, string hint, Rectangle bounds)
        {
            CardPanel panel = new CardPanel { Bounds = bounds, Radius = 12, Fill = Theme.HeaderBack, BackColor = Theme.HeaderBack };
            TextBox box = new TextBox
            {
                BorderStyle = BorderStyle.None,
                BackColor = Theme.HeaderBack,
                ForeColor = Theme.Text,
                Font = Theme.Font(13),
                Location = new Point(42, (bounds.Height - 18) / 2),
                Width = bounds.Width - 56
            };
            box.HandleCreated += (s, e) => SendMessage(box.Handle, CueBannerMessage, (IntPtr)1, hint);
            panel.Controls.Add(new IconBox(IconKind.Search) { Bounds = new Rectangle(14, (bounds.Height - 18) / 2, 18, 18) });
            panel.Controls.Add(box);
            parent.Controls.Add(panel);
            return box;
        }

        public static DataGridView Grid(float fontSize, int headerHeight, int rowHeight)
        {
            DataGridView grid = new DataGridView
            {
                BorderStyle = BorderStyle.None,
                BackgroundColor = Color.White,
                GridColor = Theme.Border,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,
                AllowUserToResizeColumns = false,
                RowHeadersVisible = false,
                MultiSelect = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                EnableHeadersVisualStyles = false,
                ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single,
                ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
                ScrollBars = ScrollBars.Vertical
            };
            grid.ColumnHeadersHeight = headerHeight;
            grid.RowTemplate.Height = rowHeight;
            grid.ColumnHeadersDefaultCellStyle.BackColor = Theme.HeaderBack;
            grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = Theme.HeaderBack;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Theme.Text;
            grid.ColumnHeadersDefaultCellStyle.SelectionForeColor = Theme.Text;
            grid.ColumnHeadersDefaultCellStyle.Font = Theme.Bold(fontSize);
            grid.DefaultCellStyle.Font = Theme.Font(fontSize);
            grid.DefaultCellStyle.ForeColor = Theme.Text;
            grid.DefaultCellStyle.BackColor = Color.White;
            grid.DefaultCellStyle.SelectionBackColor = Theme.Selection;
            grid.DefaultCellStyle.SelectionForeColor = Theme.Text;
            grid.CellPainting += PaintStatus;
            return grid;
        }

        public static void Column(DataGridView grid, string name, string title, int width, bool fill = false)
        {
            DataGridViewTextBoxColumn column = new DataGridViewTextBoxColumn
            {
                Name = name,
                HeaderText = title,
                Width = width,
                SortMode = DataGridViewColumnSortMode.NotSortable
            };

            if (fill)
            {
                column.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            }

            grid.Columns.Add(column);
        }

        public static CardPanel Frame(Control parent, DataGridView grid, Rectangle bounds)
        {
            CardPanel panel = new CardPanel { Bounds = bounds, Radius = 6 };
            grid.Bounds = new Rectangle(1, 1, bounds.Width - 2, bounds.Height - 2);
            panel.Controls.Add(grid);
            parent.Controls.Add(panel);
            return panel;
        }

        public static void Message(string error, string success)
        {
            if (error == null)
            {
                MessageBox.Show(success, "NovaHotel", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show(error, "NovaHotel", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private static void PaintStatus(object sender, DataGridViewCellPaintingEventArgs e)
        {
            DataGridView grid = (DataGridView)sender;

            if (e.RowIndex < 0 || e.ColumnIndex < 0 || grid.Columns[e.ColumnIndex].Name != "Status")
            {
                return;
            }

            string text = Convert.ToString(e.Value);
            bool red = text == "Occupied" || text == "Cancelled";
            Color back = red ? Theme.RedBack : Theme.GreenBack;
            Color fore = red ? Theme.RedText : Theme.GreenText;

            e.PaintBackground(e.CellBounds, true);
            Size size = TextRenderer.MeasureText(text, e.CellStyle.Font);
            Rectangle badge = new Rectangle(e.CellBounds.X + 8, e.CellBounds.Y + (e.CellBounds.Height - 22) / 2, size.Width + 10, 22);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            using (GraphicsPath path = Theme.Rounded(badge, 10))
            using (SolidBrush brush = new SolidBrush(back))
            {
                e.Graphics.FillPath(brush, path);
            }

            TextRenderer.DrawText(e.Graphics, text, e.CellStyle.Font, badge, fore, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            e.Handled = true;
        }
    }
}
