using System;

namespace NovaHotel.Models
{
    public enum ReservationState
    {
        Booked,
        CheckedIn,
        CheckedOut,
        Cancelled
    }

    public class Reservation
    {
        public int Id { get; set; }
        public string GuestName { get; set; }
        public int RoomNumber { get; set; }
        public DateTime CheckIn { get; set; }
        public DateTime CheckOut { get; set; }
        public decimal PricePerNight { get; set; }
        public ReservationState State { get; set; }

        public int Nights
        {
            get { return Math.Max(1, (CheckOut.Date - CheckIn.Date).Days); }
        }

        public decimal Total
        {
            get { return Nights * PricePerNight; }
        }

        public bool IsActive
        {
            get { return State == ReservationState.Booked || State == ReservationState.CheckedIn; }
        }
    }
}
