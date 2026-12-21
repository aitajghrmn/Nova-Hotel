using NovaHotel.Data;
using NovaHotel.Models;
using NovaHotel.UI;

namespace NovaHotel.Pages
{
    public class CheckPage : ReservationListPage
    {
        public CheckPage(HotelData data) : base(data, "Check In / Out")
        {
            AddAction("Check In", 328, Theme.GreenText, Data.CheckInGuest, "Guest checked in.");
            AddAction("Check Out", 500, Theme.Button, Data.CheckOutGuest, "Guest checked out. Payment: {0} AZN");
        }

        protected override bool Include(Reservation reservation)
        {
            return reservation.IsActive;
        }
    }
}
