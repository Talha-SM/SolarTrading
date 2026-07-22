using SolarTrading.Helpers;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SolarTrading.Models
{
    [Table("VendorBillHeader")]
    public class tblVendorBillHeader
    {
        [Key]
        public int BillId { get; set; }

        public string ReferenceNo { get; set; } = string.Empty;

        public DateTime BillDate { get; set; }
        public decimal Total { get; set; }
        public EStatus1 IsActive { get; set; } 

        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public string? CreatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string? UpdatedBy { get; set; }

        public int POId { get; set; }
        public int VendorId { get; set; }
        public int GRId { get; set; }

        [ForeignKey("VendorId")]
        public virtual tblVendorMaster VendorMaster { get; set; }

        [ForeignKey("POId")]
        public virtual tblPurchaseOrderHeader PurchaseOrderHeader { get; set; }

        [ForeignKey("GRId")]
        public virtual tblGoodsReceiptHeader GoodsReceiptHeader { get; set; }

        public virtual List<tblVendorBillItem> VendorBillItem { get; set; }
    }
}
