using SolarTrading.Helpers;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SolarTrading.Models
{
    [Table("DeliveryNoteHeader")]

    public class tblDeliveryNoteHeader
    {
        [Key]
        public int DNId { get; set; }
        public string ReferenceNo { get; set; } = string.Empty;
        public string? OperationType { get; set; }
        public DateTime ScheduledDate { get; set; }
        public EStatus1 IsActive { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public string? CreatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string? UpdatedBy { get; set; }
        public virtual List<tblDeliveryNoteItem> DeliveryNoteItem { get; set; }
        public int CustomerId { get; set; }

        [ForeignKey("CustomerId")]
        public virtual tblCustomerMaster CustomerMaster { get; set; }
        public int? SOId { get; set; }

        [ForeignKey("SOId")]
        public virtual tblSalesOrderHeader? SalesOrderHeader { get; set; }
        public int WarehouseId { get; set; }

        [ForeignKey("WarehouseId")]
        public virtual tblWarehouseMaster Warehouse { get; set; }
    }
}
