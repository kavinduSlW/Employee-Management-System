using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using EmployeeManagementSystem.Models;

namespace EmployeeManagementSystem.Repositories
{
    public interface IEmployeeRepository
    {
        List<Employee> GetAllEmployees();
        DataTable GetEmployeesDataTable();
        Employee GetEmployeeById(int id);
        void AddEmployee(Employee emp);
        void UpdateEmployee(Employee emp);
        void DeleteEmployee(int id);
        List<Employee> SearchEmployees(string keyword);
        DataTable GetSalaryReportByDepartment();
    }
}
