using SolarTrading.Helpers;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SolarTrading.Models
{
    [Table("RequestForQuotationHeader")]
    public class tblRequestForQuotationHeader
    {
        [Key]
        public int RFQId { get; set; }
        public string ReferenceNo { get; set; } = string.Empty;
        public DateTime OrderDeadline { get; set; }
        public decimal Total { get; set; }
        public string? TermsAndCondition { get; set; }
        public EStatus1 IsActive { get; set; } 
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public string? CreatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string? UpdatedBy { get; set; }

        public virtual List<tblRequestForQuotationItem> RequestForQuotationItem { get; set; }
        public int VendorId { get; set; }

        [ForeignKey("VendorId")]
        public virtual tblVendorMaster VendorMaster { get; set; }
    }
}
