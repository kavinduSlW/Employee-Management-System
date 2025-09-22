using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using EmployeeManagementSystem.Models;
using EmployeeManagementSystem.Repositories;

namespace EmployeeManagementSystem
{
    public partial class AddEmployeeForm : Form
    {
        private int editId = 0;
        private readonly EmployeeRepository repo;
        public AddEmployeeForm()
        {
            InitializeComponent();
            repo = new EmployeeRepository();
        }
        public AddEmployeeForm(Employee emp)
        {
            InitializeComponent();
            repo = new EmployeeRepository();

            editId = emp.Id;
            txtName.Text = emp.Name;
            txtEmail.Text = emp.Email;
            txtDepartment.Text = emp.Department;
            dtpJoiningDate.Value = emp.JoiningDate;
            txtSalary.Text = emp.Salary.ToString();
        }

        private void AddEmployeeForm_Load(object sender, EventArgs e)
        {

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                Employee emp = new Employee
                {
                    Name = txtName.Text.Trim(),
                    Email = txtEmail.Text.Trim(),
                    Department = txtDepartment.Text.Trim(),
                    JoiningDate = dtpJoiningDate.Value,
                    Salary = decimal.Parse(txtSalary.Text.Trim())
                };

                if (!emp.IsValid(out var errors))
                {
                    MessageBox.Show(string.Join("\n", errors), "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (editId > 0)
                {
                    emp.Id = editId;
                    repo.UpdateEmployee(emp);
                    MessageBox.Show("Employee updated successfully!", "Updated", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    repo.AddEmployee(emp);
                    MessageBox.Show("Employee added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }

                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

    }
}
