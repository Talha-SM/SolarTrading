using SolarTrading.Helpers;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SolarTrading.Models
{
    [Table("PurchaseOrderHeader")]
    public class tblPurchaseOrderHeader
    {
        [Key]
        public int POId { get; set; }
        public string ReferenceNo { get; set; } = string.Empty;
        public DateTime ConfirmationDate { get; set; }
        public decimal? Discount { get; set; }
        public decimal? Tax { get; set; }
        public decimal Total { get; set; }
        public string? TermsAndCondition { get; set; }
        public EStatus1 IsActive { get; set; } 
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public string? CreatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string? UpdatedBy { get; set; }

        public virtual List<tblPurchaseOrderItem> PurchaseOrderItem { get; set; }
        public int? RFQId { get; set; }

        [ForeignKey("RFQId")]
        public tblRequestForQuotationHeader? RequestForQuotationHeader { get; set; }
        public int VendorId { get; set; }

        [ForeignKey("VendorId")]
        public tblVendorMaster Vendor { get; set; }
    }
}
