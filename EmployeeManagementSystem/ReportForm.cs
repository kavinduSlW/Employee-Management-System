using EmployeeManagementSystem.Repositories;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EmployeeManagementSystem
{
    
    public partial class ReportForm : Form
    {
        private IEmployeeRepository _repo;
        public ReportForm()
        {
            InitializeComponent();
            _repo = new EmployeeRepository();
        }

        private void ReportForm_Load(object sender, EventArgs e)
        {
            
            LoadReport();
        }
        public ReportForm(IEmployeeRepository repo = null)
        {
            InitializeComponent();
            _repo = repo ?? new EmployeeRepository();
        }
        private void LoadReport()
        {
            try
            {
                DataTable dt = _repo.GetSalaryReportByDepartment();
                dgvReport.DataSource = dt;

                if (dgvReport.Columns["TotalSalary"] != null)
                    dgvReport.Columns["TotalSalary"].DefaultCellStyle.Format = "C2";

                if (dgvReport.Columns["EmployeeCount"] != null)
                    dgvReport.Columns["EmployeeCount"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading report: " + ex.Message, "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnExportReport_Click(object sender, EventArgs e)
        {
            if (dgvReport.DataSource == null)
            {
                MessageBox.Show("No report data to export.", "Export",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DataTable dt = (dgvReport.DataSource as DataTable);
            if (dt == null || dt.Rows.Count == 0)
            {
                MessageBox.Show("No data to export.", "Export",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "CSV files (*.csv)|*.csv";
                sfd.FileName = "SalaryReport.csv";
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        ExportDataTableToCsv(dt, sfd.FileName);
                        MessageBox.Show("Report exported successfully.", "Export",
                                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Export failed: " + ex.Message, "Error",
                                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }


        }
        private void ExportDataTableToCsv(DataTable dt, string path)
        {
            using (var sw = new System.IO.StreamWriter(path, false, System.Text.Encoding.UTF8))
            {
                var headers = dt.Columns.Cast<DataColumn>().Select(c => EscapeCsv(c.ColumnName));
                sw.WriteLine(string.Join(",", headers));

                foreach (DataRow row in dt.Rows)
                {
                    var fields = row.ItemArray.Select(f => EscapeCsv(f?.ToString() ?? ""));
                    sw.WriteLine(string.Join(",", fields));
                }
            }
        }
        private string EscapeCsv(string s)
        {
            if (s == null) return "";
            if (s.Contains("\"")) s = s.Replace("\"", "\"\"");
            if (s.Contains(",") || s.Contains("\"") || s.Contains("\n") || s.Contains("\r"))
                return $"\"{s}\"";
            return s;
        }
    }

}
