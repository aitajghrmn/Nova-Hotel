using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using NovaHotel.Data;
using NovaHotel.Models;
using NovaHotel.UI;

namespace NovaHotel.Pages
{
    public class RoomsPage : PageBase
    {
        private readonly DataGridView roomsGrid = Ui.Grid(13, 39, 35);
        private readonly DataGridView recentGrid = Ui.Grid(11, 39, 42);
        private readonly TextBox searchBox;
        private readonly TextBox guestBox = new TextBox();
        private readonly ComboBox roomBox = new ComboBox();
        private readonly DateTimePicker checkInPicker = new DateTimePicker();
        private readonly DateTimePicker checkOutPicker = new DateTimePicker();

        public event EventHandler ViewAllRequested;

        public RoomsPage(HotelData data) : base(data)
        {
            Controls.Add(Ui.Label("Rooms", Theme.Bold(22), 14, 28));
            searchBox = Ui.SearchBox(this, "Search room...", new Rectangle(330, 24, 330, 38));
            searchBox.TextChanged += (s, e) => FillRooms();

            BuildRoomsTable();
            BuildPhoto();
            BuildForm();
            BuildRecent();
        }

        private void BuildRoomsTable()
        {
            Ui.Column(roomsGrid, "Number", "Room No", 95);
            Ui.Column(roomsGrid, "Type", "Room Type", 120);
            Ui.Column(roomsGrid, "Price", "Price / Night", 114);
            Ui.Column(roomsGrid, "Status", "Status", 111, true);

            foreach (DataGridViewColumn column in roomsGrid.Columns)
            {
                column.DefaultCellStyle.Padding = new Padding(6, 0, 0, 0);
                column.HeaderCell.Style.Padding = new Padding(6, 0, 0, 0);
            }

            roomsGrid.CellClick += (s, e) =>
            {
                if (e.RowIndex < 0)
                {
                    return;
                }

                int number = (int)roomsGrid.Rows[e.RowIndex].Cells["Number"].Value;
                roomBox.SelectedItem = Data.Rooms.First(r => r.Number == number);
            };

            Ui.Frame(this, roomsGrid, new Rectangle(14, 78, 446, 216));
        }

        private void BuildPhoto()
        {
            PictureBox photo = new PictureBox
            {
                Bounds = new Rectangle(477, 80, 183, 213),
                SizeMode = PictureBoxSizeMode.StretchImage,
                BackColor = Theme.Bar
            };
            string path = Path.Combine(Application.StartupPath, "Resources", "room.jpg");

            if (File.Exists(path))
            {
                photo.Image = Image.FromFile(path);
            }

            Controls.Add(photo);
        }

        private void BuildForm()
        {
            CardPanel card = new CardPanel { Bounds = new Rectangle(14, 312, 277, 344) };
            card.Controls.Add(Ui.Label("New Reservation", Theme.Bold(18), 12, 16));

            card.Controls.Add(Ui.Label("Guest Name:", Theme.Font(13), 12, 63));
            CardPanel nameFrame = new CardPanel { Bounds = new Rectangle(14, 84, 249, 30), Radius = 5 };
            guestBox.BorderStyle = BorderStyle.None;
            guestBox.Font = Theme.Font(13);
            guestBox.ForeColor = Theme.Text;
            guestBox.MaxLength = 50;
            guestBox.Bounds = new Rectangle(8, 6, 233, 20);
            nameFrame.Controls.Add(guestBox);
            card.Controls.Add(nameFrame);

            card.Controls.Add(Ui.Label("Room:", Theme.Font(13), 12, 122));
            roomBox.DropDownStyle = ComboBoxStyle.DropDownList;
            roomBox.Font = Theme.Font(13);
            roomBox.Bounds = new Rectangle(14, 143, 249, 26);
            card.Controls.Add(roomBox);

            card.Controls.Add(Ui.Label("Check In:", Theme.Font(13), 12, 176));
            SetupPicker(checkInPicker, 197);
            card.Controls.Add(checkInPicker);

            card.Controls.Add(Ui.Label("Check Out:", Theme.Font(13), 12, 228));
            SetupPicker(checkOutPicker, 249);
            card.Controls.Add(checkOutPicker);

            checkInPicker.Value = DateTime.Today;
            checkOutPicker.Value = DateTime.Today.AddDays(2);
            checkInPicker.ValueChanged += (s, e) =>
            {
                if (checkOutPicker.Value.Date <= checkInPicker.Value.Date)
                {
                    checkOutPicker.Value = checkInPicker.Value.Date.AddDays(1);
                }
            };

            FlatRoundButton button = new FlatRoundButton
            {
                Text = "Book Room",
                Icon = IconKind.Calendar,
                Bounds = new Rectangle(13, 292, 251, 40)
            };
            button.Click += BookClick;
            card.Controls.Add(button);
            Controls.Add(card);
        }

        private static void SetupPicker(DateTimePicker picker, int y)
        {
            picker.Format = DateTimePickerFormat.Custom;
            picker.CustomFormat = DateFormat;
            picker.Font = Theme.Font(13);
            picker.Bounds = new Rectangle(14, y, 249, 26);
        }

        private void BuildRecent()
        {
            CardPanel card = new CardPanel { Bounds = new Rectangle(304, 312, 356, 344) };
            card.Controls.Add(Ui.Label("Reservations", Theme.Bold(18), 10, 16));

            LinkLabel viewAll = new LinkLabel
            {
                Text = "View All",
                Font = Theme.Bold(12),
                LinkColor = Theme.Accent,
                LinkBehavior = LinkBehavior.HoverUnderline,
                AutoSize = true,
                Location = new Point(292, 22)
            };
            viewAll.LinkClicked += (s, e) => ViewAllRequested?.Invoke(this, EventArgs.Empty);
            card.Controls.Add(viewAll);

            Ui.Column(recentGrid, "Id", "ID", 28);
            Ui.Column(recentGrid, "Guest", "Guest Name", 108, true);
            Ui.Column(recentGrid, "Room", "Room", 44);
            Ui.Column(recentGrid, "In", "Check In", 74);
            Ui.Column(recentGrid, "Out", "Check Out", 74);
            recentGrid.DefaultCellStyle.SelectionBackColor = Color.White;

            Ui.Frame(card, recentGrid, new Rectangle(8, 52, 340, 282));
            Controls.Add(card);
        }

        private void BookClick(object sender, EventArgs e)
        {
            Room room = roomBox.SelectedItem as Room;
            string error = Data.Book(guestBox.Text, room, checkInPicker.Value, checkOutPicker.Value);

            if (error == null)
            {
                guestBox.Clear();
                RefreshData();
            }

            Ui.Message(error, "Room booked successfully.");
        }

        private void FillRooms()
        {
            string term = searchBox.Text.Trim();
            roomsGrid.Rows.Clear();

            foreach (Room room in Data.Rooms)
            {
                string status = Data.IsOccupied(room.Number) ? "Occupied" : "Available";
                string line = room.Number + " " + room.Type + " " + status;

                if (line.IndexOf(term, StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    roomsGrid.Rows.Add(room.Number, room.Type, room.Price.ToString("0.##") + " AZN", status);
                }
            }
        }

        public override void RefreshData()
        {
            object selected = roomBox.SelectedItem;
            roomBox.Items.Clear();
            roomBox.Items.AddRange(Data.Rooms.Cast<object>().ToArray());
            roomBox.SelectedItem = selected ?? Data.Rooms.FirstOrDefault();

            FillRooms();
            recentGrid.Rows.Clear();

            foreach (Reservation r in Data.Reservations.Where(x => x.IsActive).OrderBy(x => x.Id))
            {
                recentGrid.Rows.Add(r.Id, r.GuestName, r.RoomNumber, r.CheckIn.ToString(DateFormat), r.CheckOut.ToString(DateFormat));
            }
        }
    }
}
