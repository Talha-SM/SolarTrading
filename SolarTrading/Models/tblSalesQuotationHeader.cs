using SolarTrading.Helpers;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SolarTrading.Models
{
    [Table("SalesQuotationHeader")]
    public class tblSalesQuotationHeader
    {
        [Key]
        public int SQId { get; set; }
        public string ReferenceNo { get; set; } = string.Empty;
        public DateTime QuotationDate { get; set; }
        public decimal Total { get; set; }
        public string? TermsAndCondition { get; set; }
        public EStatus1 IsActive { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public string? CreatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string? UpdatedBy { get; set; }

        public virtual List<tblSalesQuotationItem> SalesQuotationItem { get; set; }
        public int CustomerId { get; set; }

        [ForeignKey("CustomerId")]
        public virtual tblCustomerMaster CustomerMaster { get; set; }
    }
}
