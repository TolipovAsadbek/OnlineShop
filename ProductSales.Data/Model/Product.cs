using System.ComponentModel.DataAnnotations;

namespace ProductSales.Data.Model
{
    public class Product
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }
        public string Description { get; set; }

        [Required]
        public decimal Price { get; set; }
        public string PhotoFilePath { get; set; }
        public int SellerId { get; set; }
        public User Seller { get; set; }
    }
}
