using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeManagementSystem.Models
{
    public class PartTimeEmployee : Employee
    {
        public decimal HourlyRate { get; set; }
        public decimal HoursWorked { get; set; }

        public PartTimeEmployee() : base() { }

        public PartTimeEmployee(string name, string email, string department, DateTime joiningDate, decimal hourlyRate, decimal hoursWorked)
            : base(name, email, department, joiningDate, hourlyRate * hoursWorked)
        {
            HourlyRate = hourlyRate;
            HoursWorked = hoursWorked;
        }

        public override decimal CalculateSalary()
        {
            return HourlyRate * HoursWorked;
        }
    }
}
