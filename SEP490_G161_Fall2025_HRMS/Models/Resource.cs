namespace SEP490_G161_Fall2025_HRMS.Models
{
    public partial class Resource
    {
        public int ResourceId { get; set; }
        public string ResourceName { get; set; } = null!;
        public string? ResourceType { get; set; }
        public string? ResourcePath { get; set; }
        public string? Description { get; set; }

        public virtual ICollection<Permission> Permissions { get; set; } = new List<Permission>();
    }

}
