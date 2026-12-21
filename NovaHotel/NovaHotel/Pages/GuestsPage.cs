using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using NovaHotel.Data;
using NovaHotel.Models;
using NovaHotel.UI;

namespace NovaHotel.Pages
{
    public class GuestsPage : PageBase
    {
        private readonly DataGridView grid = Ui.Grid(13, 39, 36);
        private readonly TextBox searchBox;

        public GuestsPage(HotelData data) : base(data)
        {
            Controls.Add(Ui.Label("Guests", Theme.Bold(22), 14, 28));
            searchBox = Ui.SearchBox(this, "Search guest...", new Rectangle(380, 24, 280, 38));
            searchBox.TextChanged += (s, e) => RefreshData();

            Ui.Column(grid, "Guest", "Guest Name", 250, true);
            Ui.Column(grid, "Count", "Reservations", 120);
            Ui.Column(grid, "Room", "Last Room", 100);
            Ui.Column(grid, "Total", "Total Amount", 130);
            Ui.Frame(this, grid, new Rectangle(14, 78, 646, 574));
        }

        public override void RefreshData()
        {
            string term = searchBox.Text.Trim();
            grid.Rows.Clear();

            var guests = Data.Reservations
                .Where(r => r.State != ReservationState.Cancelled)
                .GroupBy(r => r.GuestName, StringComparer.OrdinalIgnoreCase)
                .Where(g => g.Key.IndexOf(term, StringComparison.OrdinalIgnoreCase) >= 0)
                .OrderBy(g => g.Key);

            foreach (var guest in guests)
            {
                Reservation last = guest.OrderByDescending(r => r.Id).First();
                grid.Rows.Add(guest.Key, guest.Count(), last.RoomNumber, guest.Sum(r => r.Total).ToString("0.##") + " AZN");
            }
        }
    }
}
