namespace FurnitureShop.Shared.Models
{
    public class Furniture
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;        
        public string Category { get; set; } = string.Empty;    
        public string Style { get; set; } = string.Empty;      
        public decimal Price { get; set; }                      
        public int InStock { get; set; }                        
    }
}