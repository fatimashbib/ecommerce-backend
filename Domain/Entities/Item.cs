namespace Domain.Entities
{
    public class Item : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
        public int StockQuantity { get; set; }
        public bool IsActive { get; set; } = true;

        public int DepartmentId { get; set; }
        
        public virtual Department Department { get; set; } = null!;
    }
}