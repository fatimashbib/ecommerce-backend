namespace Application.Items.Dtos
{
    public class ItemDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string ImageUrl { get; set; } = string.Empty; // Keep for returning the URL
        public int StockQuantity { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }

        // Department info
        public int DepartmentId { get; set; }
        public string DepartmentName { get; set; } = string.Empty;
    }

    public class ItemDetailDto : ItemDto
    {
        public string DepartmentDescription { get; set; } = string.Empty;
    }
    public class CreateItemDto
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string FileName { get; set; } = string.Empty;
        public string ContentType { get; set; } = string.Empty;
        public byte[] ImageData { get; set; } = Array.Empty<byte>();
        public int StockQuantity { get; set; }
        public int DepartmentId { get; set; }
    }

    public class UpdateItemDto
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string? FileName { get; set; }
        public string? ContentType { get; set; }
        public byte[]? ImageData { get; set; }
        public int StockQuantity { get; set; }
        public bool IsActive { get; set; }
        public int DepartmentId { get; set; }
    }
}