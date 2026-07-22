using SolarTrading.Models;
using System.ComponentModel.DataAnnotations;

namespace SolarTrading.DTOs
{
    public class PricelistMasterDTO
    {
        public int PricelistId { get; set; }

        [StringLength(15)]
        public string PricelistCode { get; set; } = string.Empty;

        [Required]
        public int VendorId { get; set; }
        public string? VendorName { get; set; }
        [Required]
        public int ProductId { get; set; }
        public string? ProductName { get; set; }

        [Range(0, double.MaxValue)]
        public decimal Quantity { get; set; }

        [Range(0, double.MaxValue)]
        public decimal UnitPrice { get; set; }

        public DateTime? ValidateDate { get; set; }

        [Range(0, double.MaxValue)]
        public decimal? Discount { get; set; }

        public DateTime? CreatedDate { get; set; }

        [StringLength(255)]
        public string? CreatedBy { get; set; }


        public DateTime? UpdatedDate { get; set; }

        [StringLength(255)]
        public string? UpdatedBy { get; set; }

        public bool IsActive { get; set; } = true;
    }



}
