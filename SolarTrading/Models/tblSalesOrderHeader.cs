using SolarTrading.Helpers;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SolarTrading.Models
{
    [Table("SalesOrderHeader")]
    public class tblSalesOrderHeader
    {
        [Key]
        public int SOId { get; set; }
        public string ReferenceNo { get; set; } = string.Empty;
        public DateTime OrderDate { get; set; }
        public decimal Total { get; set; }
        public string? TermsAndCondition { get; set; }
        public EStatus1 IsActive { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public string? CreatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string? UpdatedBy { get; set; }

        public virtual List<tblSalesOrderItem> SalesOrderItem { get; set; }
        public int? SQId { get; set; }

        [ForeignKey("SQId")]
        public tblSalesQuotationHeader? SalesQuotationHeader { get; set; }
        public int CustomerId { get; set; }

        [ForeignKey("CustomerId")]
        public tblCustomerMaster CustomerMaster { get; set; }
    }
}
