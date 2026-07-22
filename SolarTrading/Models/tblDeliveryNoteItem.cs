using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SolarTrading.Models
{
    [Table("DeliveryNoteItem")]
    public class tblDeliveryNoteItem
    {

        [Key]
        public int ItemId { get; set; }
        public int DNId { get; set; }
        public int ProductId { get; set; }
        public decimal Quantity { get; set; }

        [ForeignKey("ProductId")]
        public virtual tblProductMaster ProductMaster { get; set; }

        [ForeignKey("DNId")]
        public virtual tblDeliveryNoteHeader DeliveryNoteHeader { get; set; }

    }
}
