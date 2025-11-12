namespace PharmacyApp.Models
{
    public class Medicine
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string? ImageUrl { get; set; }

        
        public int Stock { get; set; }  
        public int? SupplierId { get; set; }

    
        public Supplier? Supplier { get; set; }

       
        public ICollection<OrderItem>? OrderItems { get; set; }
    }
}
