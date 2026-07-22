using SolarTrading.Helpers;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SolarTrading.Models
{
    public class tblPricelistMaster
    {
        [Key]
        public int PricelistId { get; set; }
        public string PricelistCode { get; set; } = string.Empty;
        public int VendorId { get; set; }
        public int ProductId { get; set; }
        public decimal Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public DateTime? ValidateDate { get; set; }
        public decimal? Discount { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public string? CreatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string? UpdatedBy { get; set; }
        public EStatus1 IsActive { get; set; } = EStatus1.Active;

        [ForeignKey("VendorId")]
        public virtual tblVendorMaster VendorMaster { get; set; }

        [ForeignKey("ProductId")]
        public virtual tblProductMaster ProductMaster { get; set; }
    }
}
