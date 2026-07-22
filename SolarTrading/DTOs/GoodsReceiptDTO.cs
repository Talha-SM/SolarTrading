using SolarTrading.Helpers;
using System.ComponentModel.DataAnnotations;

namespace SolarTrading.DTOs
{
    public class GoodsReceiptHeaderDTO : IValidatableObject
    {
        public int GRPOId { get; set; }
        [StringLength(12)]
        public string ReferenceNo { get; set; } = string.Empty;
        public int VendorId { get; set; }
        public string? VendorName { get; set; }
        public int? POId { get; set; }

        [Required(ErrorMessage = "WarehouseName is required.")]
        public int WarehouseId { get; set; }
        public string? WarehouseName { get; set; }

        [StringLength(100)]
        public string? OperationType { get; set; }

        [Required(ErrorMessage = "ScheduledDate is required.")]
        public DateTime ScheduledDate { get; set; }

        [Required(ErrorMessage = "DeadlineDate is required.")]
        public DateTime DeadlineDate { get; set; }
        public EStatus1 IsActive { get; set; } 
        public List<GoodsReceiptItemLineItemsDTO> LineItems { get; set; } = new List<GoodsReceiptItemLineItemsDTO>();

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (LineItems == null || !LineItems.Any())
            {
                yield return new ValidationResult(
                    "At least one line item is required.",
                    new[] { nameof(LineItems) });
                yield break;
            }

            // 🔴 1. DUPLICATE VEHICLE BLOCK
            var duplicateProducts = LineItems
                .Where(x => x.ProductId > 0)
                .GroupBy(x => x.ProductId)
                .Where(g => g.Count() > 1)
                .Select(g => g.Key)
                .ToList();

            if (duplicateProducts.Any())
            {
                yield return new ValidationResult(
                    "Same product cannot be selected more than once.",
                    new[] { nameof(LineItems) });
            }

            foreach (var item in LineItems)
            {
                
                // 🔴 3. NEGATIVE OR ZERO DURATION (Quantity)
                if (item.Quantity <= 0)
                {
                    yield return new ValidationResult(
                        "Quantity must be greater than zero.",
                        new[] { nameof(item.Quantity) });
                }
            }
        }

    }

    public class GoodsReceiptItemLineItemsDTO
    {
        public int GRPOId { get; set; }

        [Required(ErrorMessage = "Product is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "Product is required.")]
        public int ProductId { get; set; }
        public string? ProductName { get; set; }

        [Required(ErrorMessage = "Quantity is required.")]
        [Range(1, double.MaxValue, ErrorMessage = "Quantity must be greater than zero.")]
        public decimal Quantity { get; set; }
    }
}
