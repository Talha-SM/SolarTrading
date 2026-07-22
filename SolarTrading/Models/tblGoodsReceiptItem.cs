using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SolarTrading.Models
{
    [Table("GoodsReceiptItem")]
    public class tblGoodsReceiptItem
    {
        [Key]
        public int ItemId { get; set; }
        public int GRId { get; set; }
        public int ProductId { get; set; }
        public decimal Quantity { get; set; }

        [ForeignKey("ProductId")]
        public virtual tblProductMaster ProductMaster { get; set; }

        [ForeignKey("GRId")]
        public virtual tblGoodsReceiptHeader GoodsReceiptHeader { get; set; }

    }
}
