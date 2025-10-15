namespace Domain.Entities
{
    public class Department : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;
        
        // Navigation property
        public virtual ICollection<Item> Items { get; set; } = new List<Item>();
    }
}