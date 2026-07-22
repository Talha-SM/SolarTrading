using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SolarTrading.Models
{
    [Table("SalesOrderItem")]
    public class tblSalesOrderItem
    {
        [Key]
        public int ItemId { get; set; }
        public int ProductId { get; set; }
        public int SOId { get; set; }
        public decimal Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal Amount { get; set; }

        [ForeignKey("SOId")]
        public virtual tblSalesOrderHeader SalesOrderHeader { get; set; }

        [ForeignKey("ProductId")]
        public tblProductMaster Product { get; set; }
    }
}
