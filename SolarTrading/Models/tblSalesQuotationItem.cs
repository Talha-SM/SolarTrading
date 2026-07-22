using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SolarTrading.Models
{
    [Table("SalesQuotationItem")]
    public class tblSalesQuotationItem
    {
        [Key]
        public int ItemId { get; set; }
        public int SQId { get; set; }
        public int ProductId { get; set; }
        public decimal Quantity { get; set; }
        public string UOM { get; set; } = string.Empty;
        public decimal UnitPrice { get; set; }
        public decimal Amount { get; set; }

        [ForeignKey("SQId")]
        public virtual tblSalesQuotationHeader SalesQuotationHeader { get; set; }

        [ForeignKey("ProductId")]
        public virtual tblProductMaster ProductMaster { get; set; }
    }
}
