using System.ComponentModel.DataAnnotations; 

namespace EmployeeManagerApp2.Models
{
    public class Employees 
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Full Name")]
        public string FullName { get; set; }

        [Required]
        public string Department { get; set; }

        [Range(1, 1000000)]
        public decimal Salary { get; set; }

        public decimal CalculateAnnualBonus()
        {
            if (Salary < 0)
            {
                throw new ArgumentException("Salary cannot be negative.");
            }
            return Salary * 0.15m; // 15% of the salary as annual bonus
        }

    }
}
