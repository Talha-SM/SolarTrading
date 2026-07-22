using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SolarTrading.Models
{
    [Table("LandedCostItem")]
    public class tblLandedCostItem
    {
        [Key]
        public int LandedCostItemId { get; set; }
        public int? LandedCostId { get; set; }

        public int ProductId { get; set; }  

        public decimal Cost { get; set; }

        [ForeignKey("LandedCostId")]
        public virtual tblLandedCostHeader LandedCostHeader { get; set; }

        [ForeignKey("ProductId")]
        public tblProductMaster Product { get; set; }
    }
}
