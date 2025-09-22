using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.RegularExpressions;

namespace EmployeeManagementSystem.Models
{
    public class Employee
    {
        private int _id;
        private string _name;
        private string _email;
        private string _department;
        private DateTime _joiningDate;
        private decimal _salary;


        public int Id { get => _id; set => _id = value; }
        public string Name { get => _name; set => _name = value?.Trim(); }
        public string Email { get => _email; set => _email = value?.Trim(); }
        public string Department { get => _department; set => _department = value?.Trim(); }
        public DateTime JoiningDate { get => _joiningDate; set => _joiningDate = value; }
        public decimal Salary { get => _salary; set => _salary = value; }


        public Employee() { }

        public Employee(string name, string email, string department, DateTime joiningDate, decimal salary)
        {
            Name = name;
            Email = email;
            Department = department;
            JoiningDate = joiningDate;
            Salary = salary;
        }


        public virtual decimal CalculateSalary()
        {
            return Salary;
        }


        public bool IsValid(out List<string> errors)
        {
            errors = new List<string>();
            if (string.IsNullOrWhiteSpace(Name)) errors.Add("Name is required.");
            if (string.IsNullOrWhiteSpace(Email) || !IsValidEmail(Email)) errors.Add("Valid email is required.");
            if (Salary <= 0) errors.Add("Salary must be greater than 0.");
            if (JoiningDate == default) errors.Add("Joining date is required.");
            return errors.Count == 0;
        }

        public static bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email)) return false;
            return Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$");
        }

        public override string ToString() => $"{Name} ({Email}) - {Department} - {Salary:C}";
    }
}
