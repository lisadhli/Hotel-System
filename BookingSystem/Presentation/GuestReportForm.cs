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
    public partial class GuestReportForm : Form
    {
        private Business.ReportController reportController;

        public GuestReportForm()
        {
            reportController = new Business.ReportController();
            InitializeComponent();

            // Wire up the filter combobox event
            cboFilter.SelectedIndexChanged += cboFilter_SelectedIndexChanged;

            LoadReport();
        }

        private void LoadReport()
        {
            DataTable dt = reportController.GenerateGuestBookingsReport();
            dgvReport.DataSource = dt;

            // Format columns
            if (dgvReport.Columns.Count > 0)
            {
                dgvReport.Columns["Check-In"].DefaultCellStyle.Format = "dd/MM/yyyy";
                dgvReport.Columns["Check-Out"].DefaultCellStyle.Format = "dd/MM/yyyy";
                dgvReport.Columns["Total Amount"].DefaultCellStyle.Format = "C2";

                foreach (DataGridViewRow row in dgvReport.Rows)
                {
                    if (row.Cells["Status"].Value != null)
                    {
                        string status = row.Cells["Status"].Value.ToString();
                        if (status == "Confirmed")
                        {
                            row.Cells["Status"].Style.ForeColor = Color.Green;
                            row.Cells["Status"].Style.Font = new Font(dgvReport.Font, FontStyle.Bold);
                        }
                        else
                        {
                            row.Cells["Status"].Style.ForeColor = Color.Red;
                            row.Cells["Status"].Style.Font = new Font(dgvReport.Font, FontStyle.Bold);
                        }
                    }
                }
            }

            UpdateSummary(dt);
            ApplyFilter();
        }

        private void cboFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApplyFilter();
        }

        private void ApplyFilter()
        {
            if (dgvReport.DataSource == null || cboFilter.SelectedIndex < 0)
                return;

            DataTable dt = (DataTable)dgvReport.DataSource;
            string filter = "";

            switch (cboFilter.SelectedIndex)
            {
                case 1: filter = "Status = 'Confirmed'"; break;
                case 2: filter = "Status = 'Unconfirmed'"; break;
                default: filter = ""; break;
            }

            dt.DefaultView.RowFilter = filter;

            // Update summary based on filtered view
            UpdateSummaryFromView();
        }

        private void UpdateSummary(DataTable dt)
        {
            int totalBookings = dt.Rows.Count;
            int confirmedBookings = 0;
            decimal totalRevenue = 0;

            foreach (DataRow row in dt.Rows)
            {
                if (row["Status"].ToString() == "Confirmed")
                    confirmedBookings++;

                totalRevenue += Convert.ToDecimal(row["Total Amount"]);
            }

            lblSummary.Text = $"Total Bookings: {totalBookings} | Confirmed: {confirmedBookings} | " +
                              $"Unconfirmed: {totalBookings - confirmedBookings} | Total Revenue: R{totalRevenue:N2}";
            lblSummary.ForeColor = Color.Black;
        }

        private void UpdateSummaryFromView()
        {
            if (dgvReport.DataSource == null) return;

            DataTable dt = (DataTable)dgvReport.DataSource;
            DataView dv = dt.DefaultView;

            int totalBookings = dv.Count;
            int confirmedBookings = 0;
            decimal totalRevenue = 0;

            foreach (DataRowView rowView in dv)
            {
                if (rowView["Status"].ToString() == "Confirmed")
                    confirmedBookings++;

                totalRevenue += Convert.ToDecimal(rowView["Total Amount"]);
            }

            lblSummary.Text = $"Total Bookings: {totalBookings} | Confirmed: {confirmedBookings} | " +
                              $"Unconfirmed: {totalBookings - confirmedBookings} | Total Revenue: R{totalRevenue:N2}";
            lblSummary.ForeColor = Color.Black;
        }

        private void label1_Click(object sender, EventArgs e)
        {
            
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadReport();
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            if (dgvReport.Rows.Count == 0)
            {
                MessageBox.Show("No data to export.", "No Data", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            SaveFileDialog saveDialog = new SaveFileDialog
            {
                Filter = "CSV files (*.csv)|*.csv",
                FileName = $"Guest_Bookings_Report_{DateTime.Now:yyyyMMdd}.csv"
            };

            if (saveDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    System.Text.StringBuilder sb = new System.Text.StringBuilder();

                    // Headers
                    for (int i = 0; i < dgvReport.Columns.Count; i++)
                    {
                        sb.Append(dgvReport.Columns[i].HeaderText);
                        if (i < dgvReport.Columns.Count - 1)
                            sb.Append(",");
                    }
                    sb.AppendLine();

                    // Data (only visible rows)
                    foreach (DataGridViewRow row in dgvReport.Rows)
                    {
                        if (row.IsNewRow) continue;

                        for (int i = 0; i < dgvReport.Columns.Count; i++)
                        {
                            string value = row.Cells[i].Value?.ToString() ?? "";
                            // Escape commas and quotes in CSV
                            if (value.Contains(",") || value.Contains("\""))
                            {
                                value = "\"" + value.Replace("\"", "\"\"") + "\"";
                            }
                            sb.Append(value);
                            if (i < dgvReport.Columns.Count - 1)
                                sb.Append(",");
                        }
                        sb.AppendLine();
                    }

                    System.IO.File.WriteAllText(saveDialog.FileName, sb.ToString());
                    MessageBox.Show("Report exported successfully!", "Export Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error exporting report: {ex.Message}", "Export Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}