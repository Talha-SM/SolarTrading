using System.ComponentModel.DataAnnotations;

namespace SolarTrading.DTOs
{
    public class CustomerMasterDTO
    {
        public int CustomerId { get; set; }

        [StringLength(12)]
        public string CustomerCode { get; set; } = string.Empty;

        [Required, StringLength(100)]
        [Display(Name = "Customer Name")]
        public string CustomerName { get; set; }

        [Required(ErrorMessage = "CNIC is required")]
        [RegularExpression(@"^\d{5}-\d{7}-\d{1}$",
            ErrorMessage = "CNIC format must be 42101-7673672-1")]
        [StringLength(15)]
        public string CNIC { get; set; }

        //[Required(ErrorMessage = "Phone number is required")]
        [RegularExpression(@"^03\d{9}$",
            ErrorMessage = "Phone number must be 11 digits (e.g. 03XXXXXXXXX)")]
        [StringLength(11)]
        public string Phone { get; set; }


        [EmailAddress, StringLength(100)]
        public string Email { get; set; }

        [StringLength(255)]
        public string? Address { get; set; }

        [StringLength(50)]
        public string? City { get; set; }

        [StringLength(50)]
        public string? Country { get; set; }

        [StringLength(10)]
        public string Currency { get; set; }

        public int? Sales { get; set; } = 0;
        public int? Invoices { get; set; } = 0;

        public bool IsActive { get; set; } = true;
    }
}
