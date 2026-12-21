using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using NovaHotel.Data;
using NovaHotel.Models;
using NovaHotel.UI;

namespace NovaHotel.Pages
{
    public abstract class ReservationListPage : PageBase
    {
        protected readonly DataGridView ReservationGrid = Ui.Grid(12, 39, 36);
        private readonly TextBox searchBox;

        protected ReservationListPage(HotelData data, string title) : base(data)
        {
            Controls.Add(Ui.Label(title, Theme.Bold(22), 14, 28));
            searchBox = Ui.SearchBox(this, "Search guest or room...", new Rectangle(380, 24, 280, 38));
            searchBox.TextChanged += (s, e) => RefreshData();

            Ui.Column(ReservationGrid, "Id", "ID", 36);
            Ui.Column(ReservationGrid, "Guest", "Guest Name", 140, true);
            Ui.Column(ReservationGrid, "Room", "Room", 52);
            Ui.Column(ReservationGrid, "In", "Check In", 84);
            Ui.Column(ReservationGrid, "Out", "Check Out", 84);
            Ui.Column(ReservationGrid, "Total", "Total", 74);
            Ui.Column(ReservationGrid, "Status", "Status", 96);
            Ui.Frame(this, ReservationGrid, new Rectangle(14, 78, 646, 520));
        }

        protected abstract bool Include(Reservation reservation);

        protected void AddAction(string text, int x, Color color, Func<Reservation, string> action, string success)
        {
            FlatRoundButton button = new FlatRoundButton
            {
                Text = text,
                Fill = color,
                Bounds = new Rectangle(x, 612, 160, 40)
            };
            button.Click += (s, e) =>
            {
                Reservation reservation = Selected();

                if (reservation == null)
                {
                    Ui.Message("Please select a reservation.", null);
                    return;
                }

                string question = text + " for " + reservation.GuestName + "?";

                if (MessageBox.Show(question, "NovaHotel", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                {
                    return;
                }

                string error = action(reservation);
                RefreshData();
                Ui.Message(error, string.Format(success, reservation.Total.ToString("0.##")));
            };
            Controls.Add(button);
        }

        private Reservation Selected()
        {
            if (ReservationGrid.SelectedRows.Count == 0)
            {
                return null;
            }

            int id = (int)ReservationGrid.SelectedRows[0].Cells["Id"].Value;
            return Data.Reservations.FirstOrDefault(r => r.Id == id);
        }

        public override void RefreshData()
        {
            string term = searchBox.Text.Trim();
            ReservationGrid.Rows.Clear();

            foreach (Reservation r in Data.Reservations.Where(Include).OrderByDescending(x => x.Id))
            {
                string line = r.GuestName + " " + r.RoomNumber;

                if (line.IndexOf(term, StringComparison.OrdinalIgnoreCase) < 0)
                {
                    continue;
                }

                ReservationGrid.Rows.Add(r.Id, r.GuestName, r.RoomNumber, r.CheckIn.ToString(DateFormat),
                    r.CheckOut.ToString(DateFormat), r.Total.ToString("0.##") + " AZN", r.State.ToString());
            }
        }
    }
}
