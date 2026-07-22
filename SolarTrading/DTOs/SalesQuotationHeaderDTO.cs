using System.ComponentModel.DataAnnotations;
using static SolarTrading.Controllers.RequestForQuotationController;

namespace SolarTrading.DTOs
{
    public class SalesQuotationHeaderDTO : IValidatableObject
    {
        public int SQId { get; set; }

        [StringLength(12)]
        public string ReferenceNo { get; set; } = string.Empty;
        [Required]
        public int CustomerId { get; set; }

        [Required]
        [DataType(DataType.Date)]
        [CustomValidation(typeof(DateValidator), nameof(DateValidator.ValidateFutureDate))]
        public DateTime QuotationDate { get; set; }

        [Required]
        [Range(0, double.MaxValue)]
        public decimal Total { get; set; }

        [StringLength(250)]
        public string? TermsAndCondition { get; set; }
        public bool IsActive { get; set; } = true;

        [Required(ErrorMessage = "At least one line item is required.")]
        [MinLength(1, ErrorMessage = "At least one line item is required.")]
        public List<SalesQuotationItemLineItemsDTO> LineItems { get; set; } = new List<SalesQuotationItemLineItemsDTO>();

        // 🔥 SERVER SIDE BUSINESS VALIDATION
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

                // 🔴 5. NEGATIVE RATE
                if (item.UnitPrice <= 0)
                {
                    yield return new ValidationResult(
                        "UnitPrice must be greater than zero.",
                        new[] { nameof(item.UnitPrice) });
                }
            }
        }
    }
    public class SalesQuotationItemLineItemsDTO
    {
        public int SQId { get; set; }
        [Required]
        public int ProductId { get; set; }
        [Required]
        public decimal Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public string UOM { get; set; } = string.Empty;
        public decimal Amount { get; set; }
    }
    public class PriceListDTOs
    {
        public decimal UnitPrice { get; set; }
        public decimal Quantity { get; set; }
    }
}
