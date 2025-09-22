using System;
using EmployeeManagementSystem.Models;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Diagnostics;
using EmployeeManagementSystem.Repositories;

namespace EmployeeManagementSystem
{
    public partial class Form1 : Form
    {
        private BindingSource _bindingSource = new BindingSource();
        private IEmployeeRepository _repo;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            EmployeeRepository repo = new EmployeeRepository();

            var employees = repo.GetAllEmployees();

            dataGridView1.AutoGenerateColumns = true;
            dataGridView1.DataSource = employees;
            _repo = new EmployeeRepository();
            LoadEmployees();
            SetPlaceholderText();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                int id = (int)dataGridView1.CurrentRow.Cells["Id"].Value;

                DialogResult result = MessageBox.Show("Are you sure you want to delete this employee?",
                                                      "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    EmployeeRepository repo = new EmployeeRepository();
                    repo.DeleteEmployee(id);
                    MessageBox.Show("Employee deleted successfully!", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    LoadEmployees();
                }
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            EmployeeRepository repo = new EmployeeRepository();

            if (string.IsNullOrWhiteSpace(txtSearch.Text) || txtSearch.Text == "Search Employee")
            {
                dataGridView1.DataSource = null;
                dataGridView1.DataSource = repo.GetAllEmployees();
            }
            else
            {
                dataGridView1.DataSource = null;
                dataGridView1.DataSource = repo.SearchEmployees(txtSearch.Text.Trim());
            }
            dataGridView1.ClearSelection();
        }
        private void LoadEmployees()
        {
            DataTable dt = _repo.GetEmployeesDataTable();
            _bindingSource.DataSource = dt;
            dataGridView1.DataSource = _bindingSource;

            if (dataGridView1.Columns["Salary"] != null)
                dataGridView1.Columns["Salary"].DefaultCellStyle.Format = "C2";
            if (dataGridView1.Columns["JoiningDate"] != null)
                dataGridView1.Columns["JoiningDate"].DefaultCellStyle.Format = "yyyy-MM-dd";

            foreach (DataGridViewColumn col in dataGridView1.Columns)
                col.SortMode = DataGridViewColumnSortMode.Automatic;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            using (var addForm = new AddEmployeeForm())
            {
                if (addForm.ShowDialog() == DialogResult.OK)
                {
                    LoadEmployees();
                }
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            var emp = GetSelectedEmployee();
            if (emp == null)
            {
                MessageBox.Show("Please select an employee row to edit.", "Select row", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (var editForm = new AddEmployeeForm(emp))
            {
                if (editForm.ShowDialog() == DialogResult.OK)
                {
                    LoadEmployees();
                }
            }
        }

        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
                btnEdit_Click(sender, EventArgs.Empty);
        }
        private Employee GetSelectedEmployee()
        {
            if (dataGridView1.CurrentRow == null) return null;
            try
            {
                var row = dataGridView1.CurrentRow;
                var emp = new Employee
                {
                    Id = Convert.ToInt32(row.Cells["Id"].Value),
                    Name = row.Cells["Name"].Value?.ToString(),
                    Email = row.Cells["Email"].Value?.ToString(),
                    Department = row.Cells["Department"].Value?.ToString(),
                    JoiningDate = Convert.ToDateTime(row.Cells["JoiningDate"].Value),
                    Salary = Convert.ToDecimal(row.Cells["Salary"].Value)
                };
                return emp;
            }
            catch
            {
                return null;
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

        private void btnExportCsv_Click(object sender, EventArgs e)
        {
            var dt = _bindingSource.DataSource as DataTable;
            if (dt == null || dt.Rows.Count == 0)
            {
                MessageBox.Show("No data to export.", "Export", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "CSV files (*.csv)|*.csv";
                sfd.FileName = "Employees.csv";
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        ExportDataTableToCsv(dt, sfd.FileName);
                        MessageBox.Show("Export completed.", "Export", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Export failed: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void dataGridView1_ColumnHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            var dt = _bindingSource.DataSource as DataTable;
            if (dt == null) return;

            string colName = dataGridView1.Columns[e.ColumnIndex].DataPropertyName;
            DataView dv = dt.DefaultView;

            string currentSort = dv.Sort;
            if (string.IsNullOrEmpty(currentSort) || !currentSort.StartsWith(colName))
                dv.Sort = colName + " ASC";
            else if (currentSort.EndsWith("ASC"))
                dv.Sort = colName + " DESC";
            else
                dv.Sort = colName + " ASC";
        }

        
        public Form1(IEmployeeRepository repo = null)
        {
            InitializeComponent();
            _repo = repo ?? new EmployeeRepository();
        }

        private void btnReport_Click(object sender, EventArgs e)
        {
            ReportForm rf = new ReportForm();
            rf.ShowDialog();
        }
        private void SetPlaceholderText()
        {
            if (string.IsNullOrEmpty(txtSearch.Text))
            {
                txtSearch.Text = "Search Employee";
                txtSearch.ForeColor = Color.Gray;
            }
        }

        private void txtSearch_Leave(object sender, EventArgs e)
        {
            if(txtSearch.Text == "")
            {
                txtSearch.Text = "Search Employee";
                txtSearch.ForeColor = Color.Gray;
            }
        }

        private void txtSearch_Enter(object sender, EventArgs e)
        {
            if(txtSearch.Text == "Search Employee")
            {
                txtSearch.Text = "";
                txtSearch.ForeColor = Color.Black;
            }
        }
    }
}
