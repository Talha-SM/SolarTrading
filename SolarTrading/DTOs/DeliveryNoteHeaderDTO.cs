using SolarTrading.Helpers;
using System.ComponentModel.DataAnnotations;

namespace SolarTrading.DTOs
{
    public class DeliveryNoteHeaderDTO : IValidatableObject
    {
        public int DNId { get; set; }
        [StringLength(12)]
        public string ReferenceNo { get; set; } = string.Empty;
        public int CustomerId { get; set; }
        public string? CustomerName { get; set; }
        public int? SOId { get; set; }

        [Required(ErrorMessage = "WarehouseName is required.")]
        public int WarehouseId { get; set; }
        public string? WarehouseName { get; set; }
        [StringLength(100)]
        public string? OperationType { get; set; }

        [Required(ErrorMessage = "ScheduledDate is required.")]
        public DateTime ScheduledDate { get; set; }

        public EStatus1 IsActive { get; set; }
        public List<DeliveryNoteItemLineItemsDTO> LineItems { get; set; } = new List<DeliveryNoteItemLineItemsDTO>();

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
    public class DeliveryNoteItemLineItemsDTO
    {
        public int DNId { get; set; }
        public int ProductId { get; set; }
        public string? ProductName { get; set; }
        public decimal Quantity { get; set; }
    }
}
