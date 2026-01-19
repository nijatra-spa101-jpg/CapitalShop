using System.ComponentModel.DataAnnotations;

namespace CapitalShop.Models
{
    public class Product : BaseModel
    {
        [Required]
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        public string Description { get; set; }
        [Required]
        public string Price { get; set; }
        [Required]
        public string Image { get; set; }
    }
}
