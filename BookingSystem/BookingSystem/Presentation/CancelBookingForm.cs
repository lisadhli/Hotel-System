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
    public partial class CancelBookingForm : Form
    {
        private Business.BookingController bookingController;
        private Business.Booking currentBooking;

        public CancelBookingForm()
        {
            bookingController = new Business.BookingController();
            InitializeComponent();
        }

        
        private void DisplayBookingInfo()
        {
            lblReference.Visible = true;
            lblGuestName.Visible = true;
            lblCurrentRoom.Visible = true;
            lblCheckOut.Visible = true;
            lblCheckIn.Visible = true;
            lblStatus.Visible = true;
           

            lblReference.Text = $"Reference: {currentBooking.ReferenceNumber}";
            lblGuestName.Text = $"Guest: {currentBooking.Guest.FullName}";
            lblCurrentRoom.Text = $"Room: {currentBooking.Room.RoomNumber}";
            lblCheckIn.Text = $"Check-In: {currentBooking.CheckInDate.ToShortDateString()}";
            lblCheckOut.Text = $"Check-Out: {currentBooking.CheckOutDate.ToShortDateString()}";
            lblStatus.Text = $"Status: {currentBooking.StatusDisplay}";

           

            grpBookingInfo.Visible = true;
            btnCancel.Visible = true;

            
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
                lblReference.Visible = false;
                lblGuestName.Visible = false;
                lblCurrentRoom.Visible = false;
                lblCheckOut.Visible = false;
                lblCheckIn.Visible = false;
                lblStatus.Visible = false;
                btnCancel.Visible = false;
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

        private void btnCancel_Click_1(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                $"Are you sure you want to cancel this booking?\n\n" +
                $"Reference: {currentBooking.ReferenceNumber}\n" +
                $"Guest: {currentBooking.Guest.FullName}",
                "Confirm Cancellation",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                string error = bookingController.CancelBooking(currentBooking.BookingID);

                if (error != null)
                {
                    MessageBox.Show(error, "Error Cancelling Booking",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                MessageBox.Show("Booking cancelled successfully!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
