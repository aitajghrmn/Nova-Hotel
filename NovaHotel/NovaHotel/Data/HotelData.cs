using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using System.Xml.Serialization;
using NovaHotel.Models;

namespace NovaHotel.Data
{
    public class HotelData
    {
        private static readonly string FilePath = Path.Combine(Application.StartupPath, "hotel.xml");

        public List<Room> Rooms { get; set; }
        public List<Reservation> Reservations { get; set; }

        public HotelData()
        {
            Rooms = new List<Room>();
            Reservations = new List<Reservation>();
        }

        public static HotelData Load()
        {
            if (File.Exists(FilePath))
            {
                try
                {
                    using (FileStream stream = File.OpenRead(FilePath))
                    {
                        return (HotelData)new XmlSerializer(typeof(HotelData)).Deserialize(stream);
                    }
                }
                catch (Exception ex)
                {
                    File.Copy(FilePath, FilePath + ".bak", true);
                    MessageBox.Show("Data file could not be read. A backup was saved.\n" + ex.Message, "NovaHotel");
                }
            }

            HotelData data = CreateSample();
            data.Save();
            return data;
        }

        public void Save()
        {
            try
            {
                using (FileStream stream = File.Create(FilePath))
                {
                    new XmlSerializer(typeof(HotelData)).Serialize(stream, this);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Data could not be saved.\n" + ex.Message, "NovaHotel");
            }
        }

        private static HotelData CreateSample()
        {
            HotelData data = new HotelData();
            data.Rooms.Add(new Room(101, "Standard", 50));
            data.Rooms.Add(new Room(102, "Standard", 50));
            data.Rooms.Add(new Room(103, "Deluxe", 80));
            data.Rooms.Add(new Room(104, "Deluxe", 80));
            data.Rooms.Add(new Room(105, "Suite", 120));

            DateTime today = DateTime.Today;
            data.Add("Aysel Mammadova", data.Rooms[0], today, today.AddDays(2), ReservationState.Booked);
            data.Add("Nigar Huseynli", data.Rooms[2], today.AddDays(-1), today.AddDays(1), ReservationState.CheckedIn);
            data.Add("Elvin Aliyev", data.Rooms[4], today.AddDays(2), today.AddDays(5), ReservationState.Booked);
            return data;
        }

        private void Add(string guest, Room room, DateTime checkIn, DateTime checkOut, ReservationState state)
        {
            Reservations.Add(new Reservation
            {
                Id = Reservations.Count == 0 ? 1 : Reservations.Max(r => r.Id) + 1,
                GuestName = guest,
                RoomNumber = room.Number,
                CheckIn = checkIn.Date,
                CheckOut = checkOut.Date,
                PricePerNight = room.Price,
                State = state
            });
        }

        public bool IsOccupied(int roomNumber)
        {
            return Reservations.Any(r => r.RoomNumber == roomNumber && r.State == ReservationState.CheckedIn);
        }

        public string Book(string guest, Room room, DateTime checkIn, DateTime checkOut)
        {
            guest = (guest ?? string.Empty).Trim();

            if (guest.Length < 3)
            {
                return "Please enter the guest's full name.";
            }

            if (room == null)
            {
                return "Please select a room.";
            }

            if (checkIn.Date < DateTime.Today)
            {
                return "Check in date cannot be in the past.";
            }

            if (checkOut.Date <= checkIn.Date)
            {
                return "Check out date must be after check in date.";
            }

            bool busy = Reservations.Any(r =>
                r.IsActive &&
                r.RoomNumber == room.Number &&
                checkIn.Date < BusyUntil(r) &&
                r.CheckIn.Date < checkOut.Date);

            if (busy)
            {
                return "This room is already reserved for the selected dates.";
            }

            Add(guest, room, checkIn, checkOut, ReservationState.Booked);
            Save();
            return null;
        }

        private static DateTime BusyUntil(Reservation reservation)
        {
            DateTime tomorrow = DateTime.Today.AddDays(1);

            if (reservation.State == ReservationState.CheckedIn && reservation.CheckOut < tomorrow)
            {
                return tomorrow;
            }

            return reservation.CheckOut.Date;
        }

        public string CheckInGuest(Reservation reservation)
        {
            if (reservation.State != ReservationState.Booked)
            {
                return "This guest cannot be checked in.";
            }

            if (DateTime.Today < reservation.CheckIn.Date)
            {
                return "Check in date has not arrived yet.";
            }

            if (DateTime.Today >= reservation.CheckOut.Date)
            {
                return "This reservation has expired. Please cancel it.";
            }

            if (IsOccupied(reservation.RoomNumber))
            {
                return "The room is still occupied.";
            }

            reservation.State = ReservationState.CheckedIn;
            Save();
            return null;
        }

        public string CheckOutGuest(Reservation reservation)
        {
            if (reservation.State != ReservationState.CheckedIn)
            {
                return "Only checked in guests can be checked out.";
            }

            DateTime minimum = reservation.CheckIn.Date.AddDays(1);
            reservation.CheckOut = DateTime.Today > minimum ? DateTime.Today : minimum;
            reservation.State = ReservationState.CheckedOut;
            Save();
            return null;
        }

        public string Cancel(Reservation reservation)
        {
            if (reservation.State != ReservationState.Booked)
            {
                return "Only booked reservations can be cancelled.";
            }

            reservation.State = ReservationState.Cancelled;
            Save();
            return null;
        }
    }
}
