using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SolarTrading.Models
{
    [Table("InvoiceItem")]
    public class tblInvoiceItem
    {
        [Key]
        public int ItemId { get; set; }

        public int InvId { get; set; }
        public int ProductId { get; set; }

        public decimal Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal Amount { get; set; }

        [ForeignKey("InvId")]
        public virtual tblInvoiceHeader InvoiceHeader { get; set; }

        [ForeignKey("ProductId")]
        public virtual tblProductMaster ProductMaster { get; set; }
    }
}
