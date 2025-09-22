using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeManagementSystem.Models
{
    public class FullTimeEmployee : Employee
    {
        public decimal Benefits { get; set; } = 0m;

        public FullTimeEmployee() : base() { }

        public FullTimeEmployee(string name, string email, string department, DateTime joiningDate, decimal salary, decimal benefits = 0m)
            : base(name, email, department, joiningDate, salary)
        {
            Benefits = benefits;
        }

        public override decimal CalculateSalary()
        {
            return Salary + Benefits;
        }
    }
}
