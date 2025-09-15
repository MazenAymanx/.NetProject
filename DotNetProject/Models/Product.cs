using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DotNetProject.Models
{
    public class Product
    {
        [Key]
        public int ProductId { get; set; }

        [Required, StringLength(200)]
        public string Title { get; set; } = null!;

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }

        [StringLength(2000)]
        public string? Description { get; set; }

        [Required]
        public int Quantity { get; set; }

        [StringLength(500)]
        public string? ImagePath { get; set; }

        // FK to Category
        [Required]
        public int CategoryId { get; set; }
        public Category? Category { get; set; }
    }
}
