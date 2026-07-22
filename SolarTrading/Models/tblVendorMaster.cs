using SolarTrading.Helpers;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SolarTrading.Models
{
    [Table("VendorMaster")]
    public class tblVendorMaster
    {
        [Key]
        public int VendorId { get; set; }
        public string VendorCode { get; set; } = string.Empty;
        public string VendorName { get; set; }
        public string CNIC { get; set; }
        public string? Country { get; set; }
        public string? Address { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string? BankName { get; set; }
        public string? AccountNo { get; set; }
        public string Currency { get; set; }
        public int? Purchases { get; set; } = 0;
        public int? Invoices { get; set; } = 0;
        public EStatus1 IsActive { get; set; } = EStatus1.Active;
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public string? CreatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string? UpdatedBy { get; set; }
    }
}
