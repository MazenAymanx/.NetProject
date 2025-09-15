using System.ComponentModel.DataAnnotations;

namespace DotNetProject.Models
{
    public class User
    {
        [Key]
        public int UserId { get; set; }

        [Required, StringLength(50)]
        [Display(Name = "First Name")]
        public string FirstName { get; set; } = null!;

        [Required, StringLength(50)]
        [Display(Name = "Last Name")]
        public string LastName { get; set; } = null!;

        [Required, EmailAddress]
        public string Email { get; set; } = null!;

        // We'll store hashed password
        [Required]
        public string PasswordHash { get; set; } = null!;
    }
}
