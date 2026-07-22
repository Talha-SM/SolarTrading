using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SolarTrading.Models
{
    [Table("PurchaseOrderItem")]
    public class tblPurchaseOrderItem
    {
        [Key]
        public int ItemId { get; set; }
        public int ProductId { get; set; }
        public int POId { get; set; }
        public decimal Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal Amount { get; set; }

        [ForeignKey("POId")]
        public virtual tblPurchaseOrderHeader PurchaseOrderHeader { get; set; }

        [ForeignKey("ProductId")]
        public tblProductMaster Product { get; set; }
    }
}
