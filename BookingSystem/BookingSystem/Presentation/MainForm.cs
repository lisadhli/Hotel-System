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
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
            this.Load += main_form_Load;
        }

        private void btnMakeBooking_Click(object sender, EventArgs e)
        {
            MakeBookingForm form = new MakeBookingForm();
            form.ShowDialog();
        }

        private void main_form_Load(object sender, EventArgs e)
        {
            // Test database connection
            if (!Data.DatabaseHelper.TestConnection())
            {
                MessageBox.Show("Cannot connect to database. Please check your connection settings.",
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnChangeBooking_Click(object sender, EventArgs e)
        {
            ChangeBookingForm form = new ChangeBookingForm();
            form.ShowDialog();
        }

        private void btnCancelBooking_Click(object sender, EventArgs e)
        {
            CancelBookingForm form = new CancelBookingForm();
            form.ShowDialog();
        }

        private void btnBookingEnquiry_Click(object sender, EventArgs e)
        {
            BookingEnquiryForm form = new BookingEnquiryForm();
            form.ShowDialog();
        }

        private void btnOccupancyReport_Click(object sender, EventArgs e)
        {
            OccupancyReportForm form = new OccupancyReportForm();
            form.ShowDialog();
        }

        private void btnGuestReport_Click(object sender, EventArgs e)
        {
            GuestReportForm form = new GuestReportForm();
            form.ShowDialog();
        }

        
    }
}
