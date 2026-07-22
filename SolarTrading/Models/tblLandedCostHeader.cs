using SolarTrading.Helpers;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SolarTrading.Models
{

    [Table("landedCostHeader")]
    public class tblLandedCostHeader
    {
        [Key]
        public int LandedCostId { get; set; }

        public DateTime CostDate { get; set; }

        public int GRId { get; set; }

        public EStatus1 IsActive { get; set; } 

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        public string? CreatedBy { get; set; }

        public DateTime? UpdatedDate { get; set; }

        public string? UpdatedBy { get; set; }

        public virtual List<tblLandedCostItem> LandedCostItem { get; set; }

    }
}
