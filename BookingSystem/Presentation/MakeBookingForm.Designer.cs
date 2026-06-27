namespace PhumlaKamnandiHotel.Presentation
{
    partial class MakeBookingForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
      

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.pnlAvailability = new System.Windows.Forms.Panel();
            this.grpGuestSelection = new System.Windows.Forms.GroupBox();
            this.btnAddGuest = new System.Windows.Forms.Button();
            this.lblOr = new System.Windows.Forms.Label();
            this.cboGuest = new System.Windows.Forms.ComboBox();
            this.lblSelectGuest = new System.Windows.Forms.Label();
            this.dtpCheckOut = new System.Windows.Forms.DateTimePicker();
            this.dtpCheckIn = new System.Windows.Forms.DateTimePicker();
            this.nudGuests = new System.Windows.Forms.NumericUpDown();
            this.btnCheckAvailability = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.grpBookingDetails = new System.Windows.Forms.GroupBox();
            this.grpGuestDetails = new System.Windows.Forms.GroupBox();
            this.txtPostalCode = new System.Windows.Forms.TextBox();
            this.txtCity = new System.Windows.Forms.TextBox();
            this.txtAddress = new System.Windows.Forms.TextBox();
            this.txtPhone = new System.Windows.Forms.TextBox();
            this.txtLastName = new System.Windows.Forms.TextBox();
            this.txtFirstName = new System.Windows.Forms.TextBox();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.lblEmail = new System.Windows.Forms.Label();
            this.lblPostalCode = new System.Windows.Forms.Label();
            this.lblCity = new System.Windows.Forms.Label();
            this.lblAddress = new System.Windows.Forms.Label();
            this.lblPhone = new System.Windows.Forms.Label();
            this.lblLastName = new System.Windows.Forms.Label();
            this.lblFirstName = new System.Windows.Forms.Label();
            this.btnCreateBooking = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.grpGuestSelection.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudGuests)).BeginInit();
            this.grpBookingDetails.SuspendLayout();
            this.grpGuestDetails.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Constantia", 19.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(29, 3);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(244, 40);
            this.label1.TabIndex = 2;
            this.label1.Text = "Make a Booking";
            // 
            // pnlAvailability
            // 
            this.pnlAvailability.Location = new System.Drawing.Point(509, 220);
            this.pnlAvailability.Margin = new System.Windows.Forms.Padding(4);
            this.pnlAvailability.Name = "pnlAvailability";
            this.pnlAvailability.Size = new System.Drawing.Size(541, 246);
            this.pnlAvailability.TabIndex = 6;
            // 
            // grpGuestSelection
            // 
            this.grpGuestSelection.Controls.Add(this.btnAddGuest);
            this.grpGuestSelection.Controls.Add(this.lblOr);
            this.grpGuestSelection.Controls.Add(this.cboGuest);
            this.grpGuestSelection.Controls.Add(this.lblSelectGuest);
            this.grpGuestSelection.Location = new System.Drawing.Point(29, 486);
            this.grpGuestSelection.Margin = new System.Windows.Forms.Padding(4);
            this.grpGuestSelection.Name = "grpGuestSelection";
            this.grpGuestSelection.Padding = new System.Windows.Forms.Padding(4);
            this.grpGuestSelection.Size = new System.Drawing.Size(964, 100);
            this.grpGuestSelection.TabIndex = 7;
            this.grpGuestSelection.TabStop = false;
            this.grpGuestSelection.Text = "Guest Selection";
            // 
            // btnAddGuest
            // 
            this.btnAddGuest.Location = new System.Drawing.Point(660, 41);
            this.btnAddGuest.Margin = new System.Windows.Forms.Padding(4);
            this.btnAddGuest.Name = "btnAddGuest";
            this.btnAddGuest.Size = new System.Drawing.Size(184, 34);
            this.btnAddGuest.TabIndex = 3;
            this.btnAddGuest.Text = "Add New Guest";
            this.btnAddGuest.UseVisualStyleBackColor = true;
            this.btnAddGuest.Click += new System.EventHandler(this.btnAddGuest_Click);
            // 
            // lblOr
            // 
            this.lblOr.AutoSize = true;
            this.lblOr.Location = new System.Drawing.Point(509, 53);
            this.lblOr.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblOr.Name = "lblOr";
            this.lblOr.Size = new System.Drawing.Size(27, 16);
            this.lblOr.TabIndex = 2;
            this.lblOr.Text = "OR";
            // 
            // cboGuest
            // 
            this.cboGuest.FormattingEnabled = true;
            this.cboGuest.Location = new System.Drawing.Point(212, 49);
            this.cboGuest.Margin = new System.Windows.Forms.Padding(4);
            this.cboGuest.Name = "cboGuest";
            this.cboGuest.Size = new System.Drawing.Size(160, 24);
            this.cboGuest.TabIndex = 1;
            this.cboGuest.SelectedIndexChanged += new System.EventHandler(this.cboGuest_SelectedIndexChanged);
            // 
            // lblSelectGuest
            // 
            this.lblSelectGuest.AutoSize = true;
            this.lblSelectGuest.Location = new System.Drawing.Point(32, 49);
            this.lblSelectGuest.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblSelectGuest.Name = "lblSelectGuest";
            this.lblSelectGuest.Size = new System.Drawing.Size(132, 16);
            this.lblSelectGuest.TabIndex = 0;
            this.lblSelectGuest.Text = "Select Existing Guest";
            // 
            // dtpCheckOut
            // 
            this.dtpCheckOut.Location = new System.Drawing.Point(149, 82);
            this.dtpCheckOut.Margin = new System.Windows.Forms.Padding(4);
            this.dtpCheckOut.Name = "dtpCheckOut";
            this.dtpCheckOut.Size = new System.Drawing.Size(265, 22);
            this.dtpCheckOut.TabIndex = 1;
            // 
            // dtpCheckIn
            // 
            this.dtpCheckIn.Location = new System.Drawing.Point(149, 36);
            this.dtpCheckIn.Margin = new System.Windows.Forms.Padding(4);
            this.dtpCheckIn.Name = "dtpCheckIn";
            this.dtpCheckIn.Size = new System.Drawing.Size(265, 22);
            this.dtpCheckIn.TabIndex = 0;
            this.dtpCheckIn.ValueChanged += new System.EventHandler(this.dtpCheckIn_ValueChanged);
            // 
            // nudGuests
            // 
            this.nudGuests.Location = new System.Drawing.Point(149, 127);
            this.nudGuests.Margin = new System.Windows.Forms.Padding(4);
            this.nudGuests.Name = "nudGuests";
            this.nudGuests.Size = new System.Drawing.Size(120, 22);
            this.nudGuests.TabIndex = 2;
            // 
            // btnCheckAvailability
            // 
            this.btnCheckAvailability.Location = new System.Drawing.Point(8, 181);
            this.btnCheckAvailability.Margin = new System.Windows.Forms.Padding(4);
            this.btnCheckAvailability.Name = "btnCheckAvailability";
            this.btnCheckAvailability.Size = new System.Drawing.Size(408, 47);
            this.btnCheckAvailability.TabIndex = 3;
            this.btnCheckAvailability.Text = "Check Avaliablity";
            this.btnCheckAvailability.UseVisualStyleBackColor = true;
            this.btnCheckAvailability.Click += new System.EventHandler(this.btnCheckAvailability_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(8, 36);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(94, 16);
            this.label2.TabIndex = 4;
            this.label2.Text = "Check-In Date:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(8, 82);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(104, 16);
            this.label3.TabIndex = 5;
            this.label3.Text = "Check-Out Date:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(8, 129);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(117, 16);
            this.label4.TabIndex = 6;
            this.label4.Text = "Number of Guests:";
            // 
            // grpBookingDetails
            // 
            this.grpBookingDetails.Controls.Add(this.btnCheckAvailability);
            this.grpBookingDetails.Controls.Add(this.nudGuests);
            this.grpBookingDetails.Controls.Add(this.label4);
            this.grpBookingDetails.Controls.Add(this.dtpCheckOut);
            this.grpBookingDetails.Controls.Add(this.label2);
            this.grpBookingDetails.Controls.Add(this.dtpCheckIn);
            this.grpBookingDetails.Controls.Add(this.label3);
            this.grpBookingDetails.Location = new System.Drawing.Point(36, 220);
            this.grpBookingDetails.Margin = new System.Windows.Forms.Padding(4);
            this.grpBookingDetails.Name = "grpBookingDetails";
            this.grpBookingDetails.Padding = new System.Windows.Forms.Padding(4);
            this.grpBookingDetails.Size = new System.Drawing.Size(451, 246);
            this.grpBookingDetails.TabIndex = 8;
            this.grpBookingDetails.TabStop = false;
            this.grpBookingDetails.Text = "Booking Details";
            // 
            // grpGuestDetails
            // 
            this.grpGuestDetails.Controls.Add(this.txtPostalCode);
            this.grpGuestDetails.Controls.Add(this.txtCity);
            this.grpGuestDetails.Controls.Add(this.txtAddress);
            this.grpGuestDetails.Controls.Add(this.txtPhone);
            this.grpGuestDetails.Controls.Add(this.txtLastName);
            this.grpGuestDetails.Controls.Add(this.txtFirstName);
            this.grpGuestDetails.Controls.Add(this.txtEmail);
            this.grpGuestDetails.Controls.Add(this.lblEmail);
            this.grpGuestDetails.Controls.Add(this.lblPostalCode);
            this.grpGuestDetails.Controls.Add(this.lblCity);
            this.grpGuestDetails.Controls.Add(this.lblAddress);
            this.grpGuestDetails.Controls.Add(this.lblPhone);
            this.grpGuestDetails.Controls.Add(this.lblLastName);
            this.grpGuestDetails.Controls.Add(this.lblFirstName);
            this.grpGuestDetails.Location = new System.Drawing.Point(29, 609);
            this.grpGuestDetails.Margin = new System.Windows.Forms.Padding(4);
            this.grpGuestDetails.Name = "grpGuestDetails";
            this.grpGuestDetails.Padding = new System.Windows.Forms.Padding(4);
            this.grpGuestDetails.Size = new System.Drawing.Size(949, 188);
            this.grpGuestDetails.TabIndex = 9;
            this.grpGuestDetails.TabStop = false;
            this.grpGuestDetails.Text = "New Guest Details";
            // 
            // txtPostalCode
            // 
            this.txtPostalCode.Location = new System.Drawing.Point(407, 135);
            this.txtPostalCode.Margin = new System.Windows.Forms.Padding(4);
            this.txtPostalCode.Name = "txtPostalCode";
            this.txtPostalCode.Size = new System.Drawing.Size(132, 22);
            this.txtPostalCode.TabIndex = 13;
            // 
            // txtCity
            // 
            this.txtCity.Location = new System.Drawing.Point(125, 135);
            this.txtCity.Margin = new System.Windows.Forms.Padding(4);
            this.txtCity.Name = "txtCity";
            this.txtCity.Size = new System.Drawing.Size(132, 22);
            this.txtCity.TabIndex = 12;
            // 
            // txtAddress
            // 
            this.txtAddress.Location = new System.Drawing.Point(125, 85);
            this.txtAddress.Margin = new System.Windows.Forms.Padding(4);
            this.txtAddress.Name = "txtAddress";
            this.txtAddress.Size = new System.Drawing.Size(132, 22);
            this.txtAddress.TabIndex = 11;
            // 
            // txtPhone
            // 
            this.txtPhone.Location = new System.Drawing.Point(637, 48);
            this.txtPhone.Margin = new System.Windows.Forms.Padding(4);
            this.txtPhone.Name = "txtPhone";
            this.txtPhone.Size = new System.Drawing.Size(132, 22);
            this.txtPhone.TabIndex = 10;
            // 
            // txtLastName
            // 
            this.txtLastName.Location = new System.Drawing.Point(407, 48);
            this.txtLastName.Margin = new System.Windows.Forms.Padding(4);
            this.txtLastName.Name = "txtLastName";
            this.txtLastName.Size = new System.Drawing.Size(132, 22);
            this.txtLastName.TabIndex = 9;
            // 
            // txtFirstName
            // 
            this.txtFirstName.Location = new System.Drawing.Point(125, 48);
            this.txtFirstName.Margin = new System.Windows.Forms.Padding(4);
            this.txtFirstName.Name = "txtFirstName";
            this.txtFirstName.Size = new System.Drawing.Size(132, 22);
            this.txtFirstName.TabIndex = 8;
            // 
            // txtEmail
            // 
            this.txtEmail.Location = new System.Drawing.Point(637, 142);
            this.txtEmail.Margin = new System.Windows.Forms.Padding(4);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(132, 22);
            this.txtEmail.TabIndex = 7;
            // 
            // lblEmail
            // 
            this.lblEmail.AutoSize = true;
            this.lblEmail.Location = new System.Drawing.Point(573, 142);
            this.lblEmail.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(44, 16);
            this.lblEmail.TabIndex = 6;
            this.lblEmail.Text = "Email:";
            // 
            // lblPostalCode
            // 
            this.lblPostalCode.AutoSize = true;
            this.lblPostalCode.Location = new System.Drawing.Point(309, 135);
            this.lblPostalCode.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblPostalCode.Name = "lblPostalCode";
            this.lblPostalCode.Size = new System.Drawing.Size(89, 16);
            this.lblPostalCode.TabIndex = 5;
            this.lblPostalCode.Text = "Postal Code:*";
            // 
            // lblCity
            // 
            this.lblCity.AutoSize = true;
            this.lblCity.Location = new System.Drawing.Point(17, 135);
            this.lblCity.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblCity.Name = "lblCity";
            this.lblCity.Size = new System.Drawing.Size(37, 16);
            this.lblCity.TabIndex = 4;
            this.lblCity.Text = "City:*";
            // 
            // lblAddress
            // 
            this.lblAddress.AutoSize = true;
            this.lblAddress.Location = new System.Drawing.Point(16, 91);
            this.lblAddress.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblAddress.Name = "lblAddress";
            this.lblAddress.Size = new System.Drawing.Size(66, 16);
            this.lblAddress.TabIndex = 3;
            this.lblAddress.Text = "Address:*";
            // 
            // lblPhone
            // 
            this.lblPhone.AutoSize = true;
            this.lblPhone.Location = new System.Drawing.Point(573, 50);
            this.lblPhone.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblPhone.Name = "lblPhone";
            this.lblPhone.Size = new System.Drawing.Size(54, 16);
            this.lblPhone.TabIndex = 2;
            this.lblPhone.Text = "Phone:*";
            // 
            // lblLastName
            // 
            this.lblLastName.AutoSize = true;
            this.lblLastName.Location = new System.Drawing.Point(309, 50);
            this.lblLastName.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblLastName.Name = "lblLastName";
            this.lblLastName.Size = new System.Drawing.Size(80, 16);
            this.lblLastName.TabIndex = 1;
            this.lblLastName.Text = "Last Name:*";
            // 
            // lblFirstName
            // 
            this.lblFirstName.AutoSize = true;
            this.lblFirstName.Location = new System.Drawing.Point(12, 48);
            this.lblFirstName.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblFirstName.Name = "lblFirstName";
            this.lblFirstName.Size = new System.Drawing.Size(80, 16);
            this.lblFirstName.TabIndex = 0;
            this.lblFirstName.Text = "First Name:*";
            // 
            // btnCreateBooking
            // 
            this.btnCreateBooking.Location = new System.Drawing.Point(29, 804);
            this.btnCreateBooking.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnCreateBooking.Name = "btnCreateBooking";
            this.btnCreateBooking.Size = new System.Drawing.Size(157, 37);
            this.btnCreateBooking.TabIndex = 10;
            this.btnCreateBooking.Text = "Create Booking";
            this.btnCreateBooking.UseVisualStyleBackColor = true;
            this.btnCreateBooking.Click += new System.EventHandler(this.btnCreateBooking_Click);
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(840, 810);
            this.btnClose.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(119, 31);
            this.btnClose.TabIndex = 11;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pictureBox1.Image = global::BookingSystem.Properties.Resources.make_booking_pic;
            this.pictureBox1.Location = new System.Drawing.Point(29, 48);
            this.pictureBox1.Margin = new System.Windows.Forms.Padding(4);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(1021, 165);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 12;
            this.pictureBox1.TabStop = false;
            // 
            // MakeBookingForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1067, 854);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnCreateBooking);
            this.Controls.Add(this.grpGuestDetails);
            this.Controls.Add(this.grpBookingDetails);
            this.Controls.Add(this.grpGuestSelection);
            this.Controls.Add(this.pnlAvailability);
            this.Controls.Add(this.label1);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "MakeBookingForm";
            this.Text = "make_booking_form";
            this.Load += new System.EventHandler(this.MakeBookingForm_Load);
            this.grpGuestSelection.ResumeLayout(false);
            this.grpGuestSelection.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudGuests)).EndInit();
            this.grpBookingDetails.ResumeLayout(false);
            this.grpBookingDetails.PerformLayout();
            this.grpGuestDetails.ResumeLayout(false);
            this.grpGuestDetails.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel pnlAvailability;
        private System.Windows.Forms.GroupBox grpGuestSelection;
        private System.Windows.Forms.DateTimePicker dtpCheckOut;
        private System.Windows.Forms.DateTimePicker dtpCheckIn;
        private System.Windows.Forms.NumericUpDown nudGuests;
        private System.Windows.Forms.Button btnCheckAvailability;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.GroupBox grpBookingDetails;
        private System.Windows.Forms.Label lblSelectGuest;
        private System.Windows.Forms.ComboBox cboGuest;
        private System.Windows.Forms.Label lblOr;
        private System.Windows.Forms.Button btnAddGuest;
        private System.Windows.Forms.GroupBox grpGuestDetails;
        private System.Windows.Forms.Label lblFirstName;
        private System.Windows.Forms.Label lblLastName;
        private System.Windows.Forms.Label lblPhone;
        private System.Windows.Forms.Label lblAddress;
        private System.Windows.Forms.Label lblCity;
        private System.Windows.Forms.Label lblPostalCode;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.TextBox txtAddress;
        private System.Windows.Forms.TextBox txtPhone;
        private System.Windows.Forms.TextBox txtLastName;
        private System.Windows.Forms.TextBox txtFirstName;
        private System.Windows.Forms.TextBox txtPostalCode;
        private System.Windows.Forms.TextBox txtCity;
        private System.Windows.Forms.Button btnCreateBooking;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}