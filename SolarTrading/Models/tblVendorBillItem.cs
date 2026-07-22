using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SolarTrading.Models
{
    [Table("VendorBillItem")]
    public class tblVendorBillItem
    {
        [Key]
        public int ItemId { get; set; }

        public int BillId { get; set; }
        public int ProductId { get; set; }

        public decimal Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal Amount { get; set; }

        [ForeignKey("BillId")]
        public virtual tblVendorBillHeader VendorBillHeader { get; set; }

        [ForeignKey("ProductId")]
        public virtual tblProductMaster ProductMaster { get; set; }
    }
}
