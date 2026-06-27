using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace PhumlaKamnandiHotel.Presentation
{
    public partial class BookingEnquiryForm : Form
    {
        private Business.BookingController bookingController;

        public BookingEnquiryForm()
        {
            bookingController = new Business.BookingController();
            InitializeComponent();
        }

        private void DisplayBookings(List<Business.Booking> bookings)
        {
            try
            {
                dgvBookings.DataSource = null;
                dgvBookings.Rows.Clear();
                dgvBookings.Columns.Clear();

                dgvBookings.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

                dgvBookings.Columns.Add("Reference", "Reference");
                dgvBookings.Columns.Add("Guest", "Guest Name");
                dgvBookings.Columns.Add("Room", "Room");
                dgvBookings.Columns.Add("CheckIn", "Check-In");
                dgvBookings.Columns.Add("CheckOut", "Check-Out");
                dgvBookings.Columns.Add("Nights", "Nights");
                dgvBookings.Columns.Add("Total", "Total Amount");
                dgvBookings.Columns.Add("Status", "Status");

                foreach (var booking in bookings)
                {
                    if (booking == null) continue;

                    string guestName = booking.Guest != null ? booking.Guest.FullName : "N/A";
                    string roomNumber = booking.Room != null ? booking.Room.RoomNumber : "N/A";
                    string status = booking.StatusDisplay ?? "Unknown";

                    int rowIndex = dgvBookings.Rows.Add(
                        booking.ReferenceNumber ?? "N/A",
                        guestName,
                        roomNumber,
                        booking.CheckInDate.ToString("dd/MM/yyyy"),
                        booking.CheckOutDate.ToString("dd/MM/yyyy"),
                        booking.NumberOfNights,
                        booking.TotalAmount.ToString("C0"), 
                        status
                    );

                    // Store booking object in the row tag
                    dgvBookings.Rows[rowIndex].Tag = booking;

                    // Format the status cell
                    if (status == "Confirmed")
                    {
                        dgvBookings.Rows[rowIndex].Cells["Status"].Style.ForeColor = Color.Green;
                        dgvBookings.Rows[rowIndex].Cells["Status"].Style.Font = new Font(dgvBookings.Font, FontStyle.Bold);
                    }
                    else
                    {
                        dgvBookings.Rows[rowIndex].Cells["Status"].Style.ForeColor = Color.Red;
                        dgvBookings.Rows[rowIndex].Cells["Status"].Style.Font = new Font(dgvBookings.Font, FontStyle.Bold);
                    }
                }

                // Auto-size columns
                dgvBookings.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error displaying bookings: {ex.Message}\n\nStack Trace:\n{ex.StackTrace}",
                    "Display Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        
        private void dgvBookings_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
        private void DgvBookings_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvBookings.SelectedRows.Count == 0)
            {
                return;
            }

            Business.Booking booking = dgvBookings.SelectedRows[0].Tag as Business.Booking;
            if (booking != null)
            {
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSearch_Click_1(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtReference.Text))
                {
                    MessageBox.Show("Please enter a booking reference.", "Missing Reference",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                Business.Booking booking = bookingController.GetBookingByReference(txtReference.Text.Trim());

                if (booking == null)
                {
                    MessageBox.Show("Booking not found.", "Not Found",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    dgvBookings.DataSource = null;
                    dgvBookings.Rows.Clear();
                    return;
                }

                List<Business.Booking> bookings = new List<Business.Booking> { booking };
                DisplayBookings(bookings);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error searching for booking: {ex.Message}\n\nStack Trace:\n{ex.StackTrace}",
                    "Search Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnViewAll_Click(object sender, EventArgs e)
        {
            try
            {
                List<Business.Booking> bookings = bookingController.GetAllBookings();

                if (bookings == null || bookings.Count == 0)
                {
                    MessageBox.Show("No bookings found.", "No Bookings",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    dgvBookings.DataSource = null;
                    dgvBookings.Rows.Clear();
                    return;
                }

                DisplayBookings(bookings);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading bookings: {ex.Message}\n\nStack Trace:\n{ex.StackTrace}",
                    "Load Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
