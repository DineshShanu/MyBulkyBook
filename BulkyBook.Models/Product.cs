using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BulkyBook.Models
{
    public class Product
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string? Title { get; set; }
        public string? Description { get; set; }

        [Required]
        public string? ISBN { get; set; }

        [Required]
        public string? Author { get; set; }

        [Required, Display(Name = "List Price")]
        [Range(1, 10000, ErrorMessage = "List Price must be between 1 and 10000!")]
        public double ListPrice { get; set; }

        [Required, Display(Name = "Price for 1-50")]
        [Range(1, 10000, ErrorMessage = "Price  must be between 1 and 10000!")]
        public double Price { get; set; }

        [Required, Display(Name = "Price for 50+")]
        [Range(1, 10000, ErrorMessage = "Price  must be between 1 and 10000!")]
        public double Price50 { get; set; }

        [Required, Display(Name = "Price for 100+")]
        [Range(1, 10000, ErrorMessage = "Price must be between 1 and 10000!")]
        public double Price100 { get; set; }

        public int CategoryId { get; set; }
        [ForeignKey("CategoryId")]
        public Category? Category { get; set; }

        [Display(Name = "Product Image")]
        public string? ImageUrl { get; set; }

    }
}
