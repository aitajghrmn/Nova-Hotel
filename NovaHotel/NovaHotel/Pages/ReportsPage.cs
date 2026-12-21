using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using NovaHotel.Data;
using NovaHotel.Models;
using NovaHotel.UI;

namespace NovaHotel.Pages
{
    public class ReportsPage : PageBase
    {
        private readonly Label[] values = new Label[6];
        private readonly DataGridView grid = Ui.Grid(13, 39, 36);

        public ReportsPage(HotelData data) : base(data)
        {
            Controls.Add(Ui.Label("Reports", Theme.Bold(22), 14, 28));

            string[] titles = { "Total Rooms", "Available Rooms", "Occupied Rooms", "Active Reservations", "Earned Revenue", "Expected Revenue" };

            for (int i = 0; i < titles.Length; i++)
            {
                CardPanel card = new CardPanel { Bounds = new Rectangle(14 + (i % 3) * 219, 78 + (i / 3) * 110, 208, 98) };
                card.Controls.Add(Ui.Label(titles[i], Theme.Font(13), 14, 14));
                values[i] = Ui.Label("0", Theme.Bold(28), 12, 44);
                values[i].ForeColor = Theme.Accent;
                card.Controls.Add(values[i]);
                Controls.Add(card);
            }

            Ui.Column(grid, "Type", "Room Type", 220, true);
            Ui.Column(grid, "Rooms", "Rooms", 130);
            Ui.Column(grid, "Bookings", "Reservations", 130);
            Ui.Column(grid, "Revenue", "Total Amount", 150);
            grid.DefaultCellStyle.SelectionBackColor = Color.White;
            Ui.Frame(this, grid, new Rectangle(14, 310, 646, 200));
        }

        public override void RefreshData()
        {
            int occupied = Data.Rooms.Count(r => Data.IsOccupied(r.Number));
            var valid = Data.Reservations.Where(r => r.State != ReservationState.Cancelled).ToList();

            values[0].Text = Data.Rooms.Count.ToString();
            values[1].Text = (Data.Rooms.Count - occupied).ToString();
            values[2].Text = occupied.ToString();
            values[3].Text = valid.Count(r => r.IsActive).ToString();
            values[4].Text = valid.Where(r => r.State == ReservationState.CheckedOut).Sum(r => r.Total).ToString("0.##") + " AZN";
            values[5].Text = valid.Where(r => r.IsActive).Sum(r => r.Total).ToString("0.##") + " AZN";

            grid.Rows.Clear();

            foreach (var group in Data.Rooms.GroupBy(r => r.Type))
            {
                var bookings = valid.Where(r => group.Any(room => room.Number == r.RoomNumber)).ToList();
                grid.Rows.Add(group.Key, group.Count(), bookings.Count, bookings.Sum(r => r.Total).ToString("0.##") + " AZN");
            }
        }
    }
}
