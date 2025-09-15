using System.ComponentModel.DataAnnotations;

namespace DotNetProject.Models
{
    public class Category
    {
        [Key]
        public int CategoryId { get; set; }

        [Required, StringLength(100)]
        public string Name { get; set; } = null!;

        [StringLength(500)]
        public string? Description { get; set; }

        // Navigation
        public ICollection<Product>? Products { get; set; }
    }
}
