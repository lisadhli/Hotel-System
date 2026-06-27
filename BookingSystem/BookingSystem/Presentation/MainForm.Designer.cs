namespace PhumlaKamnandiHotel.Presentation
{
    partial class MainForm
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
            this.btnMakeBooking = new System.Windows.Forms.Button();
            this.btnChangeBooking = new System.Windows.Forms.Button();
            this.btnCancelBooking = new System.Windows.Forms.Button();
            this.btnBookingEnquiry = new System.Windows.Forms.Button();
            this.bookingPanel = new System.Windows.Forms.Panel();
            this.bookingLabel = new System.Windows.Forms.Label();
            this.reportsPanel = new System.Windows.Forms.Panel();
            this.reportLabel = new System.Windows.Forms.Label();
            this.btnGuestReport = new System.Windows.Forms.Button();
            this.btnOccupancyReport = new System.Windows.Forms.Button();
            this.btnExit = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.bookingPanel.SuspendLayout();
            this.reportsPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // btnMakeBooking
            // 
            this.btnMakeBooking.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMakeBooking.Location = new System.Drawing.Point(64, 38);
            this.btnMakeBooking.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnMakeBooking.Name = "btnMakeBooking";
            this.btnMakeBooking.Size = new System.Drawing.Size(281, 68);
            this.btnMakeBooking.TabIndex = 0;
            this.btnMakeBooking.Text = "Make a Booking";
            this.btnMakeBooking.UseVisualStyleBackColor = true;
            this.btnMakeBooking.Click += new System.EventHandler(this.btnMakeBooking_Click);
            // 
            // btnChangeBooking
            // 
            this.btnChangeBooking.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnChangeBooking.Location = new System.Drawing.Point(64, 117);
            this.btnChangeBooking.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnChangeBooking.Name = "btnChangeBooking";
            this.btnChangeBooking.Size = new System.Drawing.Size(281, 70);
            this.btnChangeBooking.TabIndex = 1;
            this.btnChangeBooking.Text = "Change Booking";
            this.btnChangeBooking.UseVisualStyleBackColor = true;
            this.btnChangeBooking.Click += new System.EventHandler(this.btnChangeBooking_Click);
            // 
            // btnCancelBooking
            // 
            this.btnCancelBooking.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCancelBooking.Location = new System.Drawing.Point(64, 207);
            this.btnCancelBooking.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnCancelBooking.Name = "btnCancelBooking";
            this.btnCancelBooking.Size = new System.Drawing.Size(281, 60);
            this.btnCancelBooking.TabIndex = 2;
            this.btnCancelBooking.Text = "Cancel Booking";
            this.btnCancelBooking.UseVisualStyleBackColor = true;
            this.btnCancelBooking.Click += new System.EventHandler(this.btnCancelBooking_Click);
            // 
            // btnBookingEnquiry
            // 
            this.btnBookingEnquiry.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBookingEnquiry.Location = new System.Drawing.Point(64, 274);
            this.btnBookingEnquiry.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnBookingEnquiry.Name = "btnBookingEnquiry";
            this.btnBookingEnquiry.Size = new System.Drawing.Size(281, 60);
            this.btnBookingEnquiry.TabIndex = 3;
            this.btnBookingEnquiry.Text = "Booking Enquiry";
            this.btnBookingEnquiry.UseVisualStyleBackColor = true;
            this.btnBookingEnquiry.Click += new System.EventHandler(this.btnBookingEnquiry_Click);
            // 
            // bookingPanel
            // 
            this.bookingPanel.BackColor = System.Drawing.Color.Transparent;
            this.bookingPanel.Controls.Add(this.bookingLabel);
            this.bookingPanel.Controls.Add(this.btnMakeBooking);
            this.bookingPanel.Controls.Add(this.btnChangeBooking);
            this.bookingPanel.Controls.Add(this.btnCancelBooking);
            this.bookingPanel.Controls.Add(this.btnBookingEnquiry);
            this.bookingPanel.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bookingPanel.Location = new System.Drawing.Point(36, 217);
            this.bookingPanel.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.bookingPanel.Name = "bookingPanel";
            this.bookingPanel.Size = new System.Drawing.Size(469, 352);
            this.bookingPanel.TabIndex = 4;
            // 
            // bookingLabel
            // 
            this.bookingLabel.AutoSize = true;
            this.bookingLabel.BackColor = System.Drawing.Color.Transparent;
            this.bookingLabel.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.bookingLabel.Location = new System.Drawing.Point(4, 0);
            this.bookingLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.bookingLabel.Name = "bookingLabel";
            this.bookingLabel.Size = new System.Drawing.Size(170, 23);
            this.bookingLabel.TabIndex = 8;
            this.bookingLabel.Text = "Booking Operations";
            // 
            // reportsPanel
            // 
            this.reportsPanel.BackColor = System.Drawing.Color.Transparent;
            this.reportsPanel.Controls.Add(this.reportLabel);
            this.reportsPanel.Controls.Add(this.btnGuestReport);
            this.reportsPanel.Controls.Add(this.btnOccupancyReport);
            this.reportsPanel.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.reportsPanel.Location = new System.Drawing.Point(639, 217);
            this.reportsPanel.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.reportsPanel.Name = "reportsPanel";
            this.reportsPanel.Size = new System.Drawing.Size(484, 352);
            this.reportsPanel.TabIndex = 5;
            // 
            // reportLabel
            // 
            this.reportLabel.AutoSize = true;
            this.reportLabel.ForeColor = System.Drawing.SystemColors.Control;
            this.reportLabel.Location = new System.Drawing.Point(4, 0);
            this.reportLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.reportLabel.Name = "reportLabel";
            this.reportLabel.Size = new System.Drawing.Size(72, 23);
            this.reportLabel.TabIndex = 2;
            this.reportLabel.Text = "Reports";
            // 
            // btnGuestReport
            // 
            this.btnGuestReport.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGuestReport.Location = new System.Drawing.Point(89, 170);
            this.btnGuestReport.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnGuestReport.Name = "btnGuestReport";
            this.btnGuestReport.Size = new System.Drawing.Size(241, 73);
            this.btnGuestReport.TabIndex = 1;
            this.btnGuestReport.Text = "Guest Booking Report";
            this.btnGuestReport.UseVisualStyleBackColor = true;
            this.btnGuestReport.Click += new System.EventHandler(this.btnGuestReport_Click);
            // 
            // btnOccupancyReport
            // 
            this.btnOccupancyReport.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnOccupancyReport.Location = new System.Drawing.Point(89, 68);
            this.btnOccupancyReport.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnOccupancyReport.Name = "btnOccupancyReport";
            this.btnOccupancyReport.Size = new System.Drawing.Size(241, 65);
            this.btnOccupancyReport.TabIndex = 0;
            this.btnOccupancyReport.Text = "Occupancy Report";
            this.btnOccupancyReport.UseVisualStyleBackColor = true;
            this.btnOccupancyReport.Click += new System.EventHandler(this.btnOccupancyReport_Click);
            // 
            // btnExit
            // 
            this.btnExit.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnExit.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnExit.Location = new System.Drawing.Point(970, 577);
            this.btnExit.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(153, 55);
            this.btnExit.TabIndex = 6;
            this.btnExit.Text = "Exit";
            this.btnExit.UseVisualStyleBackColor = true;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pictureBox1.Image = global::BookingSystem.Properties.Resources.MainFormPicture;
            this.pictureBox1.Location = new System.Drawing.Point(4, 1);
            this.pictureBox1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(1177, 208);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 7;
            this.pictureBox1.TabStop = false;
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Black;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1179, 634);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.btnExit);
            this.Controls.Add(this.reportsPanel);
            this.Controls.Add(this.bookingPanel);
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "MainForm";
            this.Text = "Home Page";
            this.bookingPanel.ResumeLayout(false);
            this.bookingPanel.PerformLayout();
            this.reportsPanel.ResumeLayout(false);
            this.reportsPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnMakeBooking;
        private System.Windows.Forms.Button btnChangeBooking;
        private System.Windows.Forms.Button btnCancelBooking;
        private System.Windows.Forms.Button btnBookingEnquiry;
        private System.Windows.Forms.Panel bookingPanel;
        private System.Windows.Forms.Panel reportsPanel;
        private System.Windows.Forms.Button btnOccupancyReport;
        private System.Windows.Forms.Button btnGuestReport;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label bookingLabel;
        private System.Windows.Forms.Label reportLabel;
    }
}