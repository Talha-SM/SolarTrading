using System.ComponentModel.DataAnnotations;

namespace SolarTrading.DTOs
{
    public class UserDTO
    {
        [Required]
        public string FullName { get; set; }

        [Required, EmailAddress]
        public string Email { get; set; }

        [Required]
        public string Password { get; set; }
    }
}
