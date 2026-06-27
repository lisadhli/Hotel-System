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
    public partial class OccupancyReportForm : Form
    {
        private Business.ReportController reportController;
        public OccupancyReportForm()
        {
            reportController = new Business.ReportController();
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            if (dgvReport.Rows.Count == 0)
            {
                MessageBox.Show("No data to export. Please generate a report first.", "No Data", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            SaveFileDialog saveDialog = new SaveFileDialog
            {
                Filter = "CSV files (*.csv)|*.csv",
                FileName = $"Occupancy_Report_{DateTime.Now:yyyyMMdd}.csv"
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

                    // Data
                    foreach (DataGridViewRow row in dgvReport.Rows)
                    {
                        if (row.IsNewRow) continue;

                        for (int i = 0; i < dgvReport.Columns.Count; i++)
                        {
                            sb.Append(row.Cells[i].Value?.ToString() ?? "");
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

        private void btnGenerate_Click(object sender, EventArgs e)
        {
            GenerateReport();
        }

        private void GenerateReport()
        {
            if (dtpEndDate.Value < dtpStartDate.Value)
            {
                MessageBox.Show("End date must be after start date.", "Invalid Date Range", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataTable dt = reportController.GenerateOccupancyReport(dtpStartDate.Value, dtpEndDate.Value);
            dgvReport.DataSource = dt;

            // Format columns
            if (dgvReport.Columns.Count > 0)
            {
                dgvReport.Columns["Date"].DefaultCellStyle.Format = "dd/MM/yyyy";
                dgvReport.Columns["Occupancy %"].DefaultCellStyle.Format = "N2";
                dgvReport.Columns["Rate"].DefaultCellStyle.Format = "C2";

                // Color coding for occupancy levels
                foreach (DataGridViewRow row in dgvReport.Rows)
                {
                    decimal occupancy = Convert.ToDecimal(row.Cells["Occupancy %"].Value);

                    if (occupancy == 100)
                        row.DefaultCellStyle.BackColor = Color.FromArgb(255, 230, 230);
                    else if (occupancy >= 80)
                        row.DefaultCellStyle.BackColor = Color.FromArgb(255, 250, 205);
                    else if (occupancy >= 50)
                        row.DefaultCellStyle.BackColor = Color.FromArgb(230, 255, 230);
                }
            }

            // Calculate summary statistics
            int totalDays = dt.Rows.Count;
            int fullyBookedDays = 0;
            decimal avgOccupancy = 0;

            foreach (DataRow row in dt.Rows)
            {
                if (Convert.ToInt32(row["Occupied Rooms"]) == 5)
                    fullyBookedDays++;

                avgOccupancy += Convert.ToDecimal(row["Occupancy %"]);
            }

            if (totalDays > 0)
                avgOccupancy /= totalDays;

            lblSummary.Text = $"Report Period: {dtpStartDate.Value:dd/MM/yyyy} to {dtpEndDate.Value:dd/MM/yyyy} | " +
                              $"Total Days: {totalDays} | Fully Booked Days: {fullyBookedDays} | " +
                              $"Average Occupancy: {avgOccupancy:N2}%";
            lblSummary.ForeColor = Color.Black;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
