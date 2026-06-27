namespace PhumlaKamnandiHotel.Presentation
{
    partial class ChangeBookingForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ChangeBookingForm));
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.lblChangeBooking = new System.Windows.Forms.Label();
            this.lblBookingRef = new System.Windows.Forms.Label();
            this.txtReference = new System.Windows.Forms.TextBox();
            this.btnSearch = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.grpBookingInfo = new System.Windows.Forms.GroupBox();
            this.lblStatus = new System.Windows.Forms.Label();
            this.lblCurrentRoom = new System.Windows.Forms.Label();
            this.lblGuestName = new System.Windows.Forms.Label();
            this.grpModify = new System.Windows.Forms.GroupBox();
            this.cboRoom = new System.Windows.Forms.ComboBox();
            this.nudGuests = new System.Windows.Forms.NumericUpDown();
            this.dtpCheckOut = new System.Windows.Forms.DateTimePicker();
            this.dtpCheckIn = new System.Windows.Forms.DateTimePicker();
            this.lblGuests = new System.Windows.Forms.Label();
            this.lblRoom = new System.Windows.Forms.Label();
            this.lblCheckOut = new System.Windows.Forms.Label();
            this.lblCheckIn = new System.Windows.Forms.Label();
            this.lblDepositAmount = new System.Windows.Forms.Label();
            this.lblTotalAmount = new System.Windows.Forms.Label();
            this.btnSave = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.grpBookingInfo.SuspendLayout();
            this.grpModify.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudGuests)).BeginInit();
            this.SuspendLayout();
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(-116, -103);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(1016, 736);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // lblChangeBooking
            // 
            this.lblChangeBooking.AutoSize = true;
            this.lblChangeBooking.BackColor = System.Drawing.Color.Black;
            this.lblChangeBooking.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblChangeBooking.ForeColor = System.Drawing.Color.White;
            this.lblChangeBooking.Location = new System.Drawing.Point(57, 80);
            this.lblChangeBooking.Name = "lblChangeBooking";
            this.lblChangeBooking.Size = new System.Drawing.Size(264, 32);
            this.lblChangeBooking.TabIndex = 1;
            this.lblChangeBooking.Text = "Change a Booking";
            // 
            // lblBookingRef
            // 
            this.lblBookingRef.AutoSize = true;
            this.lblBookingRef.BackColor = System.Drawing.Color.Black;
            this.lblBookingRef.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBookingRef.ForeColor = System.Drawing.Color.White;
            this.lblBookingRef.Location = new System.Drawing.Point(58, 126);
            this.lblBookingRef.Name = "lblBookingRef";
            this.lblBookingRef.Size = new System.Drawing.Size(177, 25);
            this.lblBookingRef.TabIndex = 2;
            this.lblBookingRef.Text = "Booking Reference";
            // 
            // txtReference
            // 
            this.txtReference.Location = new System.Drawing.Point(274, 126);
            this.txtReference.Multiline = true;
            this.txtReference.Name = "txtReference";
            this.txtReference.Size = new System.Drawing.Size(275, 22);
            this.txtReference.TabIndex = 3;
            // 
            // btnSearch
            // 
            this.btnSearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.btnSearch.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSearch.Location = new System.Drawing.Point(568, 124);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(181, 27);
            this.btnSearch.TabIndex = 4;
            this.btnSearch.Text = "Search";
            this.btnSearch.UseVisualStyleBackColor = false;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click_1);
            // 
            // btnClose
            // 
            this.btnClose.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.btnClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClose.Location = new System.Drawing.Point(643, 505);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(133, 35);
            this.btnClose.TabIndex = 6;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // grpBookingInfo
            // 
            this.grpBookingInfo.BackColor = System.Drawing.Color.Black;
            this.grpBookingInfo.Controls.Add(this.lblStatus);
            this.grpBookingInfo.Controls.Add(this.lblCurrentRoom);
            this.grpBookingInfo.Controls.Add(this.lblGuestName);
            this.grpBookingInfo.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpBookingInfo.ForeColor = System.Drawing.Color.White;
            this.grpBookingInfo.Location = new System.Drawing.Point(63, 174);
            this.grpBookingInfo.Name = "grpBookingInfo";
            this.grpBookingInfo.Size = new System.Drawing.Size(595, 131);
            this.grpBookingInfo.TabIndex = 7;
            this.grpBookingInfo.TabStop = false;
            this.grpBookingInfo.Text = "Current Booking Information";
            this.grpBookingInfo.Visible = false;
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Location = new System.Drawing.Point(17, 91);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(50, 16);
            this.lblStatus.TabIndex = 2;
            this.lblStatus.Text = "Status";
            // 
            // lblCurrentRoom
            // 
            this.lblCurrentRoom.AutoSize = true;
            this.lblCurrentRoom.Location = new System.Drawing.Point(17, 63);
            this.lblCurrentRoom.Name = "lblCurrentRoom";
            this.lblCurrentRoom.Size = new System.Drawing.Size(56, 16);
            this.lblCurrentRoom.TabIndex = 1;
            this.lblCurrentRoom.Text = "Room: ";
            // 
            // lblGuestName
            // 
            this.lblGuestName.AutoSize = true;
            this.lblGuestName.Location = new System.Drawing.Point(17, 34);
            this.lblGuestName.Name = "lblGuestName";
            this.lblGuestName.Size = new System.Drawing.Size(51, 16);
            this.lblGuestName.TabIndex = 0;
            this.lblGuestName.Text = "Guest:";
            // 
            // grpModify
            // 
            this.grpModify.BackColor = System.Drawing.Color.Black;
            this.grpModify.Controls.Add(this.cboRoom);
            this.grpModify.Controls.Add(this.nudGuests);
            this.grpModify.Controls.Add(this.dtpCheckOut);
            this.grpModify.Controls.Add(this.dtpCheckIn);
            this.grpModify.Controls.Add(this.lblGuests);
            this.grpModify.Controls.Add(this.lblRoom);
            this.grpModify.Controls.Add(this.lblCheckOut);
            this.grpModify.Controls.Add(this.lblCheckIn);
            this.grpModify.Controls.Add(this.lblDepositAmount);
            this.grpModify.Controls.Add(this.lblTotalAmount);
            this.grpModify.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpModify.ForeColor = System.Drawing.Color.White;
            this.grpModify.Location = new System.Drawing.Point(63, 311);
            this.grpModify.Name = "grpModify";
            this.grpModify.Size = new System.Drawing.Size(595, 180);
            this.grpModify.TabIndex = 8;
            this.grpModify.TabStop = false;
            this.grpModify.Text = "Modify Booking Details";
            this.grpModify.Visible = false;
            // 
            // cboRoom
            // 
            this.cboRoom.FormattingEnabled = true;
            this.cboRoom.Location = new System.Drawing.Point(163, 97);
            this.cboRoom.Name = "cboRoom";
            this.cboRoom.Size = new System.Drawing.Size(200, 24);
            this.cboRoom.TabIndex = 10;
            // 
            // nudGuests
            // 
            this.nudGuests.Location = new System.Drawing.Point(163, 127);
            this.nudGuests.Name = "nudGuests";
            this.nudGuests.Size = new System.Drawing.Size(200, 22);
            this.nudGuests.TabIndex = 9;
            // 
            // dtpCheckOut
            // 
            this.dtpCheckOut.Location = new System.Drawing.Point(163, 68);
            this.dtpCheckOut.Name = "dtpCheckOut";
            this.dtpCheckOut.Size = new System.Drawing.Size(200, 22);
            this.dtpCheckOut.TabIndex = 8;
            // 
            // dtpCheckIn
            // 
            this.dtpCheckIn.Location = new System.Drawing.Point(163, 36);
            this.dtpCheckIn.Name = "dtpCheckIn";
            this.dtpCheckIn.Size = new System.Drawing.Size(200, 22);
            this.dtpCheckIn.TabIndex = 7;
            // 
            // lblGuests
            // 
            this.lblGuests.AutoSize = true;
            this.lblGuests.Location = new System.Drawing.Point(16, 133);
            this.lblGuests.Name = "lblGuests";
            this.lblGuests.Size = new System.Drawing.Size(134, 16);
            this.lblGuests.TabIndex = 6;
            this.lblGuests.Text = "Number of Guests:";
            // 
            // lblRoom
            // 
            this.lblRoom.AutoSize = true;
            this.lblRoom.Location = new System.Drawing.Point(17, 103);
            this.lblRoom.Name = "lblRoom";
            this.lblRoom.Size = new System.Drawing.Size(52, 16);
            this.lblRoom.TabIndex = 5;
            this.lblRoom.Text = "Room:";
            // 
            // lblCheckOut
            // 
            this.lblCheckOut.AutoSize = true;
            this.lblCheckOut.Location = new System.Drawing.Point(17, 68);
            this.lblCheckOut.Name = "lblCheckOut";
            this.lblCheckOut.Size = new System.Drawing.Size(117, 16);
            this.lblCheckOut.TabIndex = 4;
            this.lblCheckOut.Text = "Check-out Date:";
            // 
            // lblCheckIn
            // 
            this.lblCheckIn.AutoSize = true;
            this.lblCheckIn.Location = new System.Drawing.Point(17, 36);
            this.lblCheckIn.Name = "lblCheckIn";
            this.lblCheckIn.Size = new System.Drawing.Size(108, 16);
            this.lblCheckIn.TabIndex = 3;
            this.lblCheckIn.Text = "Check-in Date:";
            // 
            // lblDepositAmount
            // 
            this.lblDepositAmount.AutoSize = true;
            this.lblDepositAmount.Location = new System.Drawing.Point(391, 68);
            this.lblDepositAmount.Name = "lblDepositAmount";
            this.lblDepositAmount.Size = new System.Drawing.Size(95, 16);
            this.lblDepositAmount.TabIndex = 2;
            this.lblDepositAmount.Text = "New Deposit";
            // 
            // lblTotalAmount
            // 
            this.lblTotalAmount.AutoSize = true;
            this.lblTotalAmount.Location = new System.Drawing.Point(391, 36);
            this.lblTotalAmount.Name = "lblTotalAmount";
            this.lblTotalAmount.Size = new System.Drawing.Size(81, 16);
            this.lblTotalAmount.TabIndex = 1;
            this.lblTotalAmount.Text = "New Total:";
            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.btnSave.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSave.Location = new System.Drawing.Point(64, 505);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(133, 35);
            this.btnSave.TabIndex = 9;
            this.btnSave.Text = "Save Changes";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Visible = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click_1);
            // 
            // ChangeBookingForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 552);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.grpModify);
            this.Controls.Add(this.grpBookingInfo);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnSearch);
            this.Controls.Add(this.txtReference);
            this.Controls.Add(this.lblBookingRef);
            this.Controls.Add(this.lblChangeBooking);
            this.Controls.Add(this.pictureBox1);
            this.Name = "ChangeBookingForm";
            this.Text = "ChangeBookingForm";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.grpBookingInfo.ResumeLayout(false);
            this.grpBookingInfo.PerformLayout();
            this.grpModify.ResumeLayout(false);
            this.grpModify.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudGuests)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label lblChangeBooking;
        private System.Windows.Forms.Label lblBookingRef;
        private System.Windows.Forms.TextBox txtReference;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.GroupBox grpBookingInfo;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Label lblCurrentRoom;
        private System.Windows.Forms.Label lblGuestName;
        private System.Windows.Forms.GroupBox grpModify;
        private System.Windows.Forms.Label lblDepositAmount;
        private System.Windows.Forms.Label lblTotalAmount;
        private System.Windows.Forms.DateTimePicker dtpCheckOut;
        private System.Windows.Forms.DateTimePicker dtpCheckIn;
        private System.Windows.Forms.Label lblGuests;
        private System.Windows.Forms.Label lblRoom;
        private System.Windows.Forms.Label lblCheckOut;
        private System.Windows.Forms.Label lblCheckIn;
        private System.Windows.Forms.NumericUpDown nudGuests;
        private System.Windows.Forms.ComboBox cboRoom;
        private System.Windows.Forms.Button btnSave;
    }
}