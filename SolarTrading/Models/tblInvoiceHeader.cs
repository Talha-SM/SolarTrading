using SolarTrading.Helpers;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SolarTrading.Models
{
    [Table("InvoiceHeader")]
    public class tblInvoiceHeader
    {
        [Key]
        public int InvId { get; set; }

        public string ReferenceNo { get; set; } = string.Empty;

        public DateTime InvoiceDate { get; set; }
        public DateTime DeliveryDate { get; set; }
        public decimal Total { get; set; }
        public EStatus1 IsActive { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public string? CreatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string? UpdatedBy { get; set; }

        public int SOId { get; set; }
        public int CustomerId { get; set; }

        [ForeignKey("CustomerId")]
        public virtual tblCustomerMaster CustomerMaster { get; set; }

        [ForeignKey("SOId")]
        public virtual tblSalesOrderHeader SalesOrderHeader { get; set; }

        public virtual List<tblInvoiceItem> InvoiceItem { get; set; }
    }
}
