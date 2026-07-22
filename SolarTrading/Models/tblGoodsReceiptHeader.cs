using SolarTrading.Helpers;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SolarTrading.Models
{
    [Table("GoodsReceiptHeader")]
    public class tblGoodsReceiptHeader
    {
        [Key]
        public int GRId { get; set; }
        public string ReferenceNo { get; set; } = string.Empty;
        public string? OperationType { get; set; }
        public DateTime ScheduledDate { get; set; }
        public DateTime DeadlineDate { get; set; }
        public EStatus1 IsActive { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public string? CreatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string? UpdatedBy { get; set; }
        public virtual List<tblGoodsReceiptItem> GoodsReceiptItem { get; set; }
        public int VendorId { get; set; }

        [ForeignKey("VendorId")]
        public virtual tblVendorMaster Vendor { get; set; }
        public int? POId { get; set; }

        [ForeignKey("POId")]
        public virtual tblPurchaseOrderHeader? PurchaseOrderHeader { get; set; }
        public int WarehouseId { get; set; }

        [ForeignKey("WarehouseId")]
        public virtual tblWarehouseMaster Warehouse { get; set; }
    }
}
