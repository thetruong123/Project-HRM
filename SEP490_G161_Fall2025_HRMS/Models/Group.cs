namespace SEP490_G161_Fall2025_HRMS.Models
{
    public partial class Group
    {
        public int GroupId { get; set; }
        public string Name { get; set; } = null!;
        public string? Description { get; set; }

        public virtual ICollection<User> Users { get; set; } = new List<User>();
        public virtual ICollection<Role> Roles { get; set; } = new List<Role>();
    }
}
