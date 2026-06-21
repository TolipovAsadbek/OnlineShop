using System.ComponentModel.DataAnnotations;

namespace ProductSales.Data.Model
{
    public class User
    {
        public int Id { get; set; }
        [Required]
        public string UserName { get; set; }
        [Required]
        public string Email { get; set; }
        [Required]
        public string Password { get; set; }
        public Roles Role { get; set; }

    }
}
