using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SolarTrading.DTOs
{
    public class InventoryDTO
    {
        public int Id { get; set; }

        [Required]
        public int WarehouseId { get; set; }

        [Required]
        public int ProductId { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Quantity { get; set; }
    }

    public class InventoryReportDTO
    {
        public string ProductName { get; set; } = string.Empty;
        public string WarehouseName { get; set; } = string.Empty;
        public string UOM { get; set; } = string.Empty;
        public decimal QtyIn { get; set; }
        public decimal QtyOut { get; set; }
        public decimal Available { get; set; }
    }

    public class ValuationReportDTO
    {
        public int GRId { get; set; }
        public string ReferenceNo { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;

        public string WarehouseName { get; set; } = string.Empty;
        public decimal Qty { get; set; }
        public string UOM { get; set; } = string.Empty;
        public decimal? UnitPrice { get; set; }
        public decimal Total { get; set; }
        public bool IsLandedCost { get; set; } = false;
    }
}
