namespace SEP490_G161_Fall2025_HRMS.Models
{
    public class Salary
    {
        public int SalaryId { get; set; }
        public decimal BaseSalary { get; set; }

        public virtual ICollection<Employee> Employees { get; set; } = new List<Employee>();
    }
}
