using NovaHotel.Data;
using NovaHotel.Models;
using NovaHotel.UI;

namespace NovaHotel.Pages
{
    public class ReservationsPage : ReservationListPage
    {
        public ReservationsPage(HotelData data) : base(data, "Reservations")
        {
            AddAction("Cancel Reservation", 500, Theme.RedText, Data.Cancel, "Reservation cancelled.");
        }

        protected override bool Include(Reservation reservation)
        {
            return true;
        }
    }
}
