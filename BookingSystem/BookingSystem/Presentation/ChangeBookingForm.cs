using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PhumlaKamnandiHotel.Presentation
{
    public partial class ChangeBookingForm : Form
    {
        private Business.BookingController bookingController;
        private Business.Booking currentBooking;


        public ChangeBookingForm()
        {
            bookingController = new Business.BookingController();
            InitializeComponent();
        }

        private void DisplayBookingInfo()
        {
            lblGuestName.Text = $"Guest: {currentBooking.Guest.FullName}";
            lblCurrentRoom.Text = $"Room: {currentBooking.Room.RoomNumber}";
            lblStatus.Text = $"Status: {currentBooking.StatusDisplay}";

            dtpCheckIn.Value = currentBooking.CheckInDate;
            dtpCheckOut.Value = currentBooking.CheckOutDate;
            nudGuests.Value = currentBooking.NumberOfGuests;

            LoadAvailableRooms();
            UpdatePricing();

            grpBookingInfo.Visible = true;
            grpModify.Visible = true;
            btnSave.Visible = true;

            dtpCheckIn.ValueChanged += (s, e) => { LoadAvailableRooms(); UpdatePricing(); };
            dtpCheckOut.ValueChanged += (s, e) => { LoadAvailableRooms(); UpdatePricing(); };
        }

        private void LoadAvailableRooms()
        {
            cboRoom.Items.Clear();
            List<Business.Room> rooms = Data.RoomDB.GetAvailableRooms(dtpCheckIn.Value, dtpCheckOut.Value);

            // Add current room if not in the list
            bool currentRoomFound = false;
            foreach (var room in rooms)
            {
                if (room.RoomID == currentBooking.RoomID)
                {
                    currentRoomFound = true;
                    break;
                }
            }

            if (!currentRoomFound)
            {
                rooms.Insert(0, currentBooking.Room);
            }

            foreach (var room in rooms)
            {
                cboRoom.Items.Add(room);
            }

            cboRoom.DisplayMember = "RoomNumber";

            // Select current room
            for (int i = 0; i < cboRoom.Items.Count; i++)
            {
                Business.Room room = cboRoom.Items[i] as Business.Room;
                if (room.RoomID == currentBooking.RoomID)
                {
                    cboRoom.SelectedIndex = i;
                    break;
                }
            }
        }

        private void UpdatePricing()
        {
            decimal newTotal = bookingController.CalculateTotalAmount(dtpCheckIn.Value, dtpCheckOut.Value);
            decimal newDeposit = bookingController.CalculateDepositAmount(newTotal);

            lblTotalAmount.Text = $"New Total: R{newTotal:N2}";
            lblDepositAmount.Text = $"New Deposit: R{newDeposit:N2}";
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSearch_Click_1(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtReference.Text))
            {
                MessageBox.Show("Please enter a booking reference.", "Missing Reference",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            currentBooking = bookingController.GetBookingByReference(txtReference.Text.Trim());

            if (currentBooking == null)
            {
                MessageBox.Show("Booking not found.", "Not Found",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                grpBookingInfo.Visible = false;
                grpModify.Visible = false;
                btnSave.Visible = false;
                return;
            }

            if (currentBooking.Status == "Cancelled")
            {
                MessageBox.Show("This booking has been cancelled and cannot be modified.", "Cancelled Booking",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DisplayBookingInfo();
        }

        private void btnSave_Click_1(object sender, EventArgs e)
        {
            if (cboRoom.SelectedItem == null)
            {
                MessageBox.Show("Please select a room.", "No Room Selected",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Business.Room selectedRoom = cboRoom.SelectedItem as Business.Room;

            string error = bookingController.UpdateBooking(
                currentBooking,
                selectedRoom.RoomID,
                dtpCheckIn.Value,
                dtpCheckOut.Value,
                (int)nudGuests.Value);

            if (error != null)
            {
                MessageBox.Show(error, "Error Updating Booking",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            MessageBox.Show("Booking updated successfully!", "Success",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.Close();
        }
    }
}
