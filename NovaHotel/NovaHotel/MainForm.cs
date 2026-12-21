using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using NovaHotel.Data;
using NovaHotel.Pages;
using NovaHotel.UI;

namespace NovaHotel
{
    public class MainForm : Form
    {
        private readonly HotelData data = HotelData.Load();
        private readonly NavButton[] buttons = new NavButton[5];
        private readonly PageBase[] pages = new PageBase[5];
        private readonly Label clockLabel;
        private readonly Timer timer = new Timer();

        public MainForm()
        {
            Text = "Hotel Registration System";
            AutoScaleMode = AutoScaleMode.None;
            ClientSize = new Size(856, 702);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Theme.Background;
            Icon = Icons.AppIcon();

            BuildSidebar();
            BuildPages();
            clockLabel = BuildStatusBar();

            timer.Interval = 1000;
            timer.Tick += (s, e) => UpdateClock();
            timer.Start();
            UpdateClock();
            ShowPage(0);
        }

        private void BuildSidebar()
        {
            Panel sidebar = new Panel { Bounds = new Rectangle(0, 0, 182, 668) };
            sidebar.Paint += PaintSidebar;

            string[] names = { "Rooms", "Reservations", "Guests", "Check In / Out", "Reports" };
            IconKind[] icons = { IconKind.Bed, IconKind.Calendar, IconKind.Users, IconKind.Door, IconKind.Chart };
            int[] tops = { 186, 240, 291, 341, 391 };

            for (int i = 0; i < names.Length; i++)
            {
                int index = i;
                buttons[i] = new NavButton(names[i], icons[i]) { Bounds = new Rectangle(8, tops[i], 166, 49) };
                buttons[i].Click += (s, e) => ShowPage(index);
                sidebar.Controls.Add(buttons[i]);
            }

            Controls.Add(sidebar);
        }

        private void PaintSidebar(object sender, PaintEventArgs e)
        {
            Panel sidebar = (Panel)sender;
            Graphics g = e.Graphics;

            using (LinearGradientBrush brush = new LinearGradientBrush(sidebar.ClientRectangle, Theme.SidebarTop, Theme.SidebarBottom, 90f))
            {
                g.FillRectangle(brush, sidebar.ClientRectangle);
            }

            Icons.DrawLogo(g, new Rectangle(61, 34, 62, 58), Color.FromArgb(226, 222, 255), Color.FromArgb(190, 182, 250));

            using (Font title = Theme.Bold(26))
            using (Font subtitle = Theme.Font(13))
            {
                TextRenderer.DrawText(g, "NovaHotel", title, new Rectangle(0, 100, 182, 34), Color.White, TextFormatFlags.HorizontalCenter);
                TextRenderer.DrawText(g, "Stay Better", subtitle, new Rectangle(0, 138, 182, 20), Color.FromArgb(200, 196, 235), TextFormatFlags.HorizontalCenter);
            }

            PaintSkyline(g);
        }

        private static void PaintSkyline(Graphics g)
        {
            Rectangle[] buildings =
            {
                new Rectangle(8, 610, 24, 46),
                new Rectangle(35, 560, 28, 96),
                new Rectangle(68, 590, 22, 66),
                new Rectangle(94, 548, 32, 108),
                new Rectangle(130, 578, 26, 78),
                new Rectangle(160, 618, 18, 38)
            };

            using (Pen pen = new Pen(Color.FromArgb(110, 100, 180)))
            using (SolidBrush window = new SolidBrush(Color.FromArgb(110, 100, 180)))
            {
                foreach (Rectangle b in buildings)
                {
                    g.DrawRectangle(pen, b);

                    for (int y = b.Y + 8; y < b.Bottom - 8; y += 12)
                    {
                        for (int x = b.X + 6; x < b.Right - 6; x += 9)
                        {
                            g.FillRectangle(window, x, y, 3, 5);
                        }
                    }
                }

                g.DrawArc(pen, -30, 650, 242, 40, 180, 180);
            }
        }

        private void BuildPages()
        {
            RoomsPage rooms = new RoomsPage(data);
            rooms.ViewAllRequested += (s, e) => ShowPage(1);

            pages[0] = rooms;
            pages[1] = new ReservationsPage(data);
            pages[2] = new GuestsPage(data);
            pages[3] = new CheckPage(data);
            pages[4] = new ReportsPage(data);

            foreach (PageBase page in pages)
            {
                page.Bounds = new Rectangle(182, 0, 674, 668);
                page.Visible = false;
                Controls.Add(page);
            }
        }

        private Label BuildStatusBar()
        {
            Panel bar = new Panel { Bounds = new Rectangle(0, 668, 856, 34), BackColor = Theme.Bar };
            bar.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

                using (SolidBrush brush = new SolidBrush(Theme.Accent))
                {
                    e.Graphics.FillEllipse(brush, 15, 11, 12, 12);
                }
            };

            bar.Controls.Add(Ui.Label("Ready", Theme.Font(13), 34, 8));
            bar.Controls.Add(new IconBox(IconKind.Clock) { Bounds = new Rectangle(712, 8, 18, 18) });
            Label clock = Ui.Label(string.Empty, Theme.Font(13), 736, 8);
            bar.Controls.Add(clock);
            Controls.Add(bar);
            return clock;
        }

        private void UpdateClock()
        {
            clockLabel.Text = DateTime.Now.ToString("dd.MM.yyyy  HH:mm");
        }

        private void ShowPage(int index)
        {
            pages[index].RefreshData();

            for (int i = 0; i < pages.Length; i++)
            {
                pages[i].Visible = i == index;
                buttons[i].Active = i == index;
            }
        }
    }
}
