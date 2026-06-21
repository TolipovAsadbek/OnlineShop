using System.ComponentModel.DataAnnotations;

namespace ProductSales.ViewModels
{
    public class ProductCreateViewModel
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }
        public string Description { get; set; }

        [Required]
        public decimal Price { get; set; }

        public IFormFile Photo { get; set; }
    }
}
