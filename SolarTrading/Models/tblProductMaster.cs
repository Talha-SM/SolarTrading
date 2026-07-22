using SolarTrading.Helpers;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SolarTrading.Models
{
    [Table("ProductMaster")]
    public class tblProductMaster
    {
        [Key]
        public int ProductId { get; set; }

        public string ProductCode { get; set; } = string.Empty;

        public string ProductName { get; set; }

        public string? ProductDescription { get; set; }

        public string ProductCategory { get; set; } = string.Empty;
        public string ProductType{ get; set; }

        public bool IsLandedCost { get; set; }

        public int? In { get; set; } = 0;

        public int? Out { get; set; } = 0;

        public string UOM { get; set; } = string.Empty;

        public decimal? CostPrice { get; set; }

        public decimal? SalePrice { get; set; }

        public string? Currency { get; set; }

        public int? QuantityOnHand { get; set; } = 0;

        public int? ReorderLevel { get; set; } = 0;

        public bool CanBePurchased { get; set; } = false;

        public bool CanBeSold { get; set; } = false;

        public EStatus1 IsActive { get; set; } = EStatus1.Active;

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        public string? CreatedBy { get; set; }

        public DateTime? UpdatedDate { get; set; }

        public string? UpdatedBy { get; set; }
    }

}
