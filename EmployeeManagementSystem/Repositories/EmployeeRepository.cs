using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;
using System.Data.SqlClient;
using EmployeeManagementSystem.Models;
using System.Data;

namespace EmployeeManagementSystem.Repositories
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly string connectionString;

        public EmployeeRepository()
        {
            connectionString = ConfigurationManager.ConnectionStrings["EmployeeDB"].ConnectionString;
        }

        public List<Employee> GetAllEmployees()
        {
            List<Employee> employees = new List<Employee>();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT Id, Name, Email, Department, JoiningDate, Salary FROM Employee";
                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    Employee emp = new Employee
                    {
                        Id = (int)reader["Id"],
                        Name = reader["Name"].ToString(),
                        Email = reader["Email"].ToString(),
                        Department = reader["Department"].ToString(),
                        JoiningDate = Convert.ToDateTime(reader["JoiningDate"]),
                        Salary = Convert.ToDecimal(reader["Salary"])
                    };
                    employees.Add(emp);
                }
            }
            return employees;
        }

        public void AddEmployee(Employee emp)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = @"INSERT INTO Employee (Name, Email, Department, JoiningDate, Salary) 
                                 VALUES (@Name, @Email, @Department, @JoiningDate, @Salary)";
                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@Name", emp.Name);
                cmd.Parameters.AddWithValue("@Email", emp.Email);
                cmd.Parameters.AddWithValue("@Department", emp.Department);
                cmd.Parameters.AddWithValue("@JoiningDate", emp.JoiningDate);
                cmd.Parameters.AddWithValue("@Salary", emp.Salary);

                cmd.ExecuteNonQuery();
            }
        }

        public void UpdateEmployee(Employee emp)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = @"UPDATE Employee 
                                 SET Name=@Name, Email=@Email, Department=@Department, JoiningDate=@JoiningDate, Salary=@Salary
                                 WHERE Id=@Id";
                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@Id", emp.Id);
                cmd.Parameters.AddWithValue("@Name", emp.Name);
                cmd.Parameters.AddWithValue("@Email", emp.Email);
                cmd.Parameters.AddWithValue("@Department", emp.Department);
                cmd.Parameters.AddWithValue("@JoiningDate", emp.JoiningDate);
                cmd.Parameters.AddWithValue("@Salary", emp.Salary);

                cmd.ExecuteNonQuery();
            }
        }

        public void DeleteEmployee(int id)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "DELETE FROM Employee WHERE Id=@Id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Id", id);
                cmd.ExecuteNonQuery();
            }
        }

        public List<Employee> SearchEmployees(string keyword)
        {
            List<Employee> employees = new List<Employee>();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = @"SELECT Id, Name, Email, Department, JoiningDate, Salary 
                                 FROM Employee 
                                 WHERE Name LIKE @Keyword OR Department LIKE @Keyword";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Keyword", "%" + keyword + "%");
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    Employee emp = new Employee
                    {
                        Id = (int)reader["Id"],
                        Name = reader["Name"].ToString(),
                        Email = reader["Email"].ToString(),
                        Department = reader["Department"].ToString(),
                        JoiningDate = Convert.ToDateTime(reader["JoiningDate"]),
                        Salary = Convert.ToDecimal(reader["Salary"])
                    };
                    employees.Add(emp);
                }
            }
            return employees;
        }
        public DataTable GetEmployeesDataTable()
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT Id, Name, Email, Department, JoiningDate, Salary FROM Employee";
                using (SqlDataAdapter da = new SqlDataAdapter(query, conn))
                {
                    da.Fill(dt);
                }
            }
            return dt;
        }
        public DataTable GetSalaryReportByDepartment()
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = @"
            SELECT 
                ISNULL(Department, 'Unassigned') AS Department, 
                COUNT(*) AS EmployeeCount,
                ISNULL(SUM(Salary), 0) AS TotalSalary
            FROM Employee
            GROUP BY Department
            ORDER BY TotalSalary DESC";
                using (SqlDataAdapter da = new SqlDataAdapter(query, conn))
                {
                    da.Fill(dt);
                }
            }
            return dt;
        }
        public Employee GetEmployeeById(int id)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT Id, Name, Email, Department, JoiningDate, Salary FROM Employee WHERE Id = @Id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Id", id);
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    return new Employee
                    {
                        Id = (int)reader["Id"],
                        Name = reader["Name"].ToString(),
                        Email = reader["Email"].ToString(),
                        Department = reader["Department"].ToString(),
                        JoiningDate = Convert.ToDateTime(reader["JoiningDate"]),
                        Salary = Convert.ToDecimal(reader["Salary"])
                    };
                }
            }
            return null;
        }

    }
}
