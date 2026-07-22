using System.ComponentModel.DataAnnotations;

namespace SolarTrading.Models
{
    public class tblUser
    {
        [Key]
        public int UserId { get; set; }

        public string FullName { get; set; }
        public string Email { get; set; }
        public string PasswordHash { get; set; }

        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
