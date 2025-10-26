using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee
{
    internal class Employee
    {
        private string fullName;
        private int salary;
        private int yearsOfExperience;

        public string FullName
        {
            get { return fullName; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Name cannot be empty");
                }
                fullName = value;
            }
        }
        
        public int Salary
        {
            get { return salary; }
            set
            {
                if (value < 800)
                {
                    throw new ArgumentOutOfRangeException("Salary cannot be under 800");
                }
                salary = value;
            }
        }
        
        public int YearsOfExperience
        {
            get { return yearsOfExperience; }
            set
            {
                if (value < 0 || value > 50)
                {
                    throw new ArgumentOutOfRangeException("Years Of Experience must be between 0 and 50");
                }
                yearsOfExperience = value;
            }
        }

        public Employee(string fullName, int salary, int yearsOfExperience)
        {
            this.FullName = fullName;
            this.Salary = salary;
            this.YearsOfExperience = yearsOfExperience;
        }
    }
}
