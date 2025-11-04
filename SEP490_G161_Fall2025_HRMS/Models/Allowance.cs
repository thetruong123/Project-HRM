namespace SEP490_G161_Fall2025_HRMS.Models
{
    public class Allowance
    {
        public int AllowanceId { get; set; }
        public string Name { get; set; } = null!;
        public decimal Amount { get; set; }
        public virtual ICollection<Employee> Employees { get; set; } = new List<Employee>();
    }
}
