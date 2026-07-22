using System.ComponentModel.DataAnnotations;

namespace SolarTrading.DTOs
{
    public class VendorMasterDTO
    {
        public int VendorId { get; set; }

        [StringLength(12)]
        public string VendorCode { get; set; } = string.Empty;

        [Required, StringLength(100)]
        public string VendorName { get; set; }

        [Required(ErrorMessage = "ID number is required")]
        [RegularExpression(@"^\d{17}[\dXx]$",
            ErrorMessage = "Invalid Chinese ID number format")]
        [StringLength(18, MinimumLength = 18)]
        public string CNIC { get; set; }

        [StringLength(50)]
        public string? Country { get; set; }

        [StringLength(255)]
        public string? Address { get; set; }

        //[Required(ErrorMessage = "Phone number is required")]
        [RegularExpression(@"^\+86\d{1,10}$",
            ErrorMessage = "Phone must start with +86 followed by up to 10 digits.")]
        [StringLength(13)]
        public string Phone { get; set; }


        [EmailAddress, StringLength(100)]
        public string Email { get; set; }

        [StringLength(100)]
        public string? BankName { get; set; }

        [StringLength(30)]
        public string? AccountNo { get; set; }

        [StringLength(10)]
        public string Currency { get; set; }

        public int? Purchases { get; set; } = 0;
        public int? Invoices { get; set; } = 0;

        public bool IsActive { get; set; } = true;
    }
}
