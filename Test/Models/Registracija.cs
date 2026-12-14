using System.ComponentModel.DataAnnotations;

namespace Test.Models
{
    public class Registracija
    {
        [Required]
        [StringLength(30, MinimumLength = 3)]
        public string Username { get; set; } = "";

        [Required]
        [EmailAddress]
        public string Email { get; set; } = "";

        [Required]
        [MinLength(8)]
        public string Password { get; set; } = "";
    }
}