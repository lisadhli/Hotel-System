using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using PhumlaKamnandiHotel.Data;

namespace PhumlaKamnandiHotel.Presentation
{
    public partial class MakeBookingForm : Form
    {
        private Business.BookingController bookingController;
        private Business.GuestController guestController;
        private List<Business.Room> availableRooms;
        private Business.Guest selectedGuest;
        private Business.Booking createdBooking;

        private ComboBox cboRoom;

        public MakeBookingForm()
        {
            InitializeComponent();
            bookingController = new Business.BookingController();
            guestController = new Business.GuestController();
            LoadGuests();
        }

        private void LoadGuests()
        {
            cboGuest.Items.Clear();
            cboGuest.Items.Add("-- Select Guest --");

            List<Business.Guest> guests = guestController.GetAllGuests();
            foreach (var guest in guests)
            {
                cboGuest.Items.Add(guest);
            }

            cboGuest.DisplayMember = "FullName";
            cboGuest.SelectedIndex = 0;
        }

        // Validation method for guest details
        private string ValidateGuestDetails()
        {
            try
            {
                string firstName = txtFirstName.Text.Trim();
                string lastName = txtLastName.Text.Trim();
                string address = txtAddress.Text.Trim();
                string city = txtCity.Text.Trim();
                string postalCode = txtPostalCode.Text.Trim();
                string phone = txtPhone.Text.Trim();
                string email = txtEmail.Text.Trim();

                // First Name validation
                if (string.IsNullOrWhiteSpace(firstName))
                    return "First name is required.";

                if (!Regex.IsMatch(firstName, @"^[a-zA-Z\s]+$"))
                    return "First name can only contain letters and spaces.";

                // Last Name validation
                if (string.IsNullOrWhiteSpace(lastName))
                    return "Last name is required.";

                if (!Regex.IsMatch(lastName, @"^[a-zA-Z\s]+$"))
                    return "Last name can only contain letters and spaces.";

                // Address validation
                if (string.IsNullOrWhiteSpace(address))
                    return "Address is required.";

                // City validation
                if (string.IsNullOrWhiteSpace(city))
                    return "City is required.";

                if (!Regex.IsMatch(city, @"^[a-zA-Z\s]+$"))
                    return "City can only contain letters and spaces.";

                // Postal Code validation (South African format - 4 digits)
                if (string.IsNullOrWhiteSpace(postalCode))
                    return "Postal code is required.";

                if (!Regex.IsMatch(postalCode, @"^\d{4}$"))
                    return "Postal code must be exactly 4 digits.";

                // Phone validation (South African format - 10 digits)
                if (string.IsNullOrWhiteSpace(phone))
                    return "Phone number is required.";

                if (!Regex.IsMatch(phone, @"^\d{10}$"))
                    return "Phone number must be exactly 10 digits.";

                // Email validation
                if (string.IsNullOrWhiteSpace(email))
                    return "Email is required.";

                if (!Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                    return "Invalid email format.";

                // All validations passed
                return null;
            }
            catch (Exception ex)
            {
                return $"Validation error: {ex.Message}";
            }
        }

        private void btnCreateBooking_Click(object sender, EventArgs e)
        {
            try
            {
                if (cboRoom == null || cboRoom.SelectedIndex < 0)
                {
                    MessageBox.Show("Please check availability and select a room.", "No Room Selected",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                Business.Room selectedRoom = cboRoom.SelectedItem as Business.Room;
                int numberOfGuests = (int)nudGuests.Value;
                decimal totalAmount = bookingController.CalculateTotalAmount(dtpCheckIn.Value, dtpCheckOut.Value);
                decimal depositAmount = bookingController.CalculateDepositAmount(totalAmount);

                // Create new guest and booking if needed
                if (grpGuestDetails.Visible)
                {
                    // Validate guest details before adding
                    string validationError = ValidateGuestDetails();
                    if (validationError != null)
                    {
                        MessageBox.Show(validationError, "Validation Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    // Add guest and booking to database in one transaction
                    int bookingId = BookingDB.AddGuestAndBooking(
                        txtFirstName.Text, txtLastName.Text, txtAddress.Text,
                        txtCity.Text, txtPostalCode.Text, txtPhone.Text, txtEmail.Text,
                        selectedRoom.RoomID, dtpCheckIn.Value, dtpCheckOut.Value,
                        numberOfGuests, totalAmount, depositAmount,
                        out string dbErrorMessage);

                    if (bookingId == 0)
                    {
                        MessageBox.Show(dbErrorMessage ?? "Failed to create booking", "Error Adding Guest",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    // Get the created booking
                    createdBooking = bookingController.GetBookingById(bookingId);
                    if (createdBooking == null)
                    {
                        MessageBox.Show("Booking was created but could not be retrieved.", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }
                else if (selectedGuest == null)
                {
                    MessageBox.Show("Please select a guest or add a new guest.", "No Guest Selected",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                else
                {
                    // Use existing guest - create booking normally
                    string bookingError = bookingController.CreateBooking(
                        selectedGuest.GuestID,
                        selectedRoom.RoomID,
                        dtpCheckIn.Value,
                        dtpCheckOut.Value,
                        numberOfGuests,
                        out createdBooking);

                    if (bookingError != null)
                    {
                        MessageBox.Show(bookingError, "Error Creating Booking", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }

                MessageBox.Show(
                    $"Booking created successfully!\n\n" +
                    $"Reference Number: {createdBooking.ReferenceNumber}\n" +
                    $"Guest: {createdBooking.Guest.FullName}\n" +
                    $"Room: {createdBooking.Room.RoomNumber}\n" +
                    $"Check-In: {createdBooking.CheckInDate:dd/MM/yyyy}\n" +
                    $"Check-Out: {createdBooking.CheckOutDate:dd/MM/yyyy}\n" +
                    $"Total Amount: R{createdBooking.TotalAmount:N2}\n" +
                    $"Deposit Required: R{createdBooking.DepositAmount:N2}\n" +
                    $"Status: {createdBooking.StatusDisplay}",
                    "Booking Created", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Show payment option
                DialogResult result = MessageBox.Show(
                    "Would you like to process the deposit payment now?",
                    "Process Payment", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    ShowPaymentDialog();
                }
                else
                {
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Unexpected error: {ex.Message}\n\nStack trace:\n{ex.StackTrace}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCheckAvailability_Click(object sender, EventArgs e)
        {
            if (dtpCheckOut.Value <= dtpCheckIn.Value)
            {
                MessageBox.Show("Check-out date must be after check-in date.", "Invalid Dates",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Validate number of guests is at least 1
            if ((int)nudGuests.Value < 1)
            {
                MessageBox.Show("At least one guest is required.", "Invalid Guest Count",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                nudGuests.Value = 1;
                return;
            }

            pnlAvailability.Controls.Clear();
            availableRooms = bookingController.CheckRoomAvailability(dtpCheckIn.Value, dtpCheckOut.Value, out List<Business.Room> rooms) ? rooms : new List<Business.Room>();

            Label lblTitle = new Label
            {
                Text = $"Available Rooms ({availableRooms.Count} of 5)",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Location = new Point(10, 10),
                AutoSize = true
            };
            pnlAvailability.Controls.Add(lblTitle);

            if (availableRooms.Count == 0)
            {
                Label lblNoRooms = new Label
                {
                    Text = "No rooms available for selected dates.\nPlease try different dates.",
                    Font = new Font("Segoe UI", 11),
                    ForeColor = Color.Red,
                    Location = new Point(10, 50),
                    AutoSize = true
                };
                pnlAvailability.Controls.Add(lblNoRooms);
                pnlAvailability.Visible = true;
                return;
            }

            // Validate if guest count exceeds available capacity
            int maxAvailableGuests = availableRooms.Count * 4;
            int numberOfGuests = (int)nudGuests.Value;

            if (numberOfGuests > maxAvailableGuests)
            {
                string dateRange = $"{dtpCheckIn.Value:dd/MM/yyyy} to {dtpCheckOut.Value:dd/MM/yyyy}";
                MessageBox.Show(
                    $"Only {maxAvailableGuests} spaces are available for {dateRange}.\n\n" +
                    $"Available rooms: {availableRooms.Count}\n" +
                    $"Capacity per room: 4 guests",
                    "Insufficient Capacity", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                nudGuests.Value = maxAvailableGuests;
                return;
            }

            // Calculate pricing
            decimal totalAmount = bookingController.CalculateTotalAmount(dtpCheckIn.Value, dtpCheckOut.Value);
            decimal depositAmount = bookingController.CalculateDepositAmount(totalAmount);
            int nights = (dtpCheckOut.Value - dtpCheckIn.Value).Days;

            Label lblPricing = new Label
            {
                Text = $"Nights: {nights}\nTotal Amount: R{totalAmount:N2}\nDeposit Required: R{depositAmount:N2} (10%)",
                Font = new Font("Segoe UI", 10),
                Location = new Point(10, 50),
                AutoSize = true
            };
            pnlAvailability.Controls.Add(lblPricing);

            Label lblSelectRoom = new Label
            {
                Text = "Select Room:",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Location = new Point(10, 130),
                AutoSize = true
            };
            pnlAvailability.Controls.Add(lblSelectRoom);

            cboRoom = new ComboBox
            {
                Location = new Point(120, 127),
                Size = new Size(200, 25),
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            foreach (var room in availableRooms)
            {
                cboRoom.Items.Add(room);
            }
            cboRoom.DisplayMember = "RoomNumber";
            if (cboRoom.Items.Count > 0) cboRoom.SelectedIndex = 0;
            cboRoom.SelectedIndexChanged += (s, ev) => btnCreateBooking.Enabled = cboGuest.SelectedIndex > 0 || grpGuestDetails.Visible;
            pnlAvailability.Controls.Add(cboRoom);

            // Set maximum guests based on available rooms (4 people per room)
            nudGuests.Minimum = 1;
            nudGuests.Maximum = maxAvailableGuests;

            pnlAvailability.Visible = true;

            if (cboGuest.SelectedIndex > 0)
            {
                btnCreateBooking.Enabled = true;
            }
        }

        private void dtpCheckIn_ValueChanged(object sender, EventArgs e)
        {
            pnlAvailability.Visible = false;
            btnCreateBooking.Enabled = false;
        }

        private void cboGuest_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboGuest.SelectedIndex > 0)
            {
                selectedGuest = cboGuest.SelectedItem as Business.Guest;
                grpGuestDetails.Visible = false;

                if (cboRoom != null && cboRoom.SelectedIndex >= 0)
                {
                    btnCreateBooking.Enabled = true;
                }
            }
            else
            {
                selectedGuest = null;
                btnCreateBooking.Enabled = false;
            }
        }

        private void btnAddGuest_Click(object sender, EventArgs e)
        {
            grpGuestDetails.Visible = !grpGuestDetails.Visible;
            cboGuest.SelectedIndex = 0;
            selectedGuest = null;

            if (grpGuestDetails.Visible)
            {
                ClearGuestFields();
                if (cboRoom != null && cboRoom.SelectedIndex >= 0)
                {
                    btnCreateBooking.Enabled = true;
                }
            }
            else
            {
                btnCreateBooking.Enabled = false;
            }
        }

        private void ClearGuestFields()
        {
            txtFirstName.Clear();
            txtLastName.Clear();
            txtAddress.Clear();
            txtCity.Clear();
            txtPostalCode.Clear();
            txtPhone.Clear();
            txtEmail.Clear();
        }

        private void ShowPaymentDialog()
        {
            Form paymentForm = new Form
            {
                Text = "Process Deposit Payment",
                Size = new Size(500, 350),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false
            };

            Label lblAmount = new Label
            {
                Text = $"Deposit Amount: R{createdBooking.DepositAmount:N2}",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                Location = new Point(30, 30),
                AutoSize = true
            };
            paymentForm.Controls.Add(lblAmount);

            Label lblCardNumber = new Label
            {
                Text = "Card Number:",
                Location = new Point(30, 80),
                AutoSize = true
            };
            paymentForm.Controls.Add(lblCardNumber);

            TextBox txtCardNumber = new TextBox
            {
                Location = new Point(30, 105),
                Size = new Size(420, 25),
                MaxLength = 16
            };
            paymentForm.Controls.Add(txtCardNumber);

            Label lblCardHolder = new Label
            {
                Text = "Cardholder Name:",
                Location = new Point(30, 145),
                AutoSize = true
            };
            paymentForm.Controls.Add(lblCardHolder);

            TextBox txtCardHolder = new TextBox
            {
                Location = new Point(30, 170),
                Size = new Size(420, 25)
            };
            paymentForm.Controls.Add(txtCardHolder);

            Button btnConfirmPayment = new Button
            {
                Text = "Confirm Payment",
                Location = new Point(30, 230),
                Size = new Size(200, 40),
                BackColor = Color.FromArgb(40, 167, 69),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 11, FontStyle.Bold)
            };
            btnConfirmPayment.FlatAppearance.BorderSize = 0;
            btnConfirmPayment.Click += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtCardNumber.Text) || string.IsNullOrWhiteSpace(txtCardHolder.Text))
                {
                    MessageBox.Show("Please enter card details.", "Missing Information",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string error = bookingController.ProcessPayment(
                    createdBooking.BookingID,
                    createdBooking.DepositAmount,
                    txtCardNumber.Text,
                    txtCardHolder.Text);

                if (error != null)
                {
                    MessageBox.Show(error, "Payment Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                MessageBox.Show(
                    "Payment processed successfully!\n" +
                    "Booking is now confirmed.\n" +
                    $"Confirmation will be sent to: {createdBooking.Guest.Email}",
                    "Payment Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);

                paymentForm.Close();
                this.Close();
            };
            paymentForm.Controls.Add(btnConfirmPayment);

            Button btnCancelPayment = new Button
            {
                Text = "Cancel",
                Location = new Point(250, 230),
                Size = new Size(200, 40),
                BackColor = Color.FromArgb(108, 117, 125),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 11, FontStyle.Bold)
            };
            btnCancelPayment.FlatAppearance.BorderSize = 0;
            btnCancelPayment.Click += (s, e) =>
            {
                paymentForm.Close();
                this.Close();
            };
            paymentForm.Controls.Add(btnCancelPayment);

            paymentForm.ShowDialog();
        }

        private void BtnProcessPayment_Click(object sender, EventArgs e)
        {
            if (createdBooking != null)
            {
                ShowPaymentDialog();
            }
        }

        protected override void Dispose(bool disposing)
        {
            base.Dispose(disposing);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void MakeBookingForm_Load(object sender, EventArgs e)
        {
            grpGuestDetails.Visible = false;
        }
    }
}