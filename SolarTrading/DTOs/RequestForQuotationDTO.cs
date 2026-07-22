using SolarTrading.Helpers;
using System.ComponentModel.DataAnnotations;
using static SolarTrading.Controllers.RequestForQuotationController;

namespace SolarTrading.DTOs
{
    public class RequestForQuotationHeaderDTO : IValidatableObject
    {
        public int RFQId { get; set; }

        [StringLength(12)]
        public string ReferenceNo { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vendor is required.")]
        public int VendorId { get; set; }

        [Required(ErrorMessage = "Order Deadline is required.")]
        [DataType(DataType.Date)]
        [CustomValidation(typeof(DateValidator), nameof(DateValidator.ValidateFutureDate))]
        public DateTime OrderDeadline { get; set; }

        [Range(0, double.MaxValue)]
        public decimal Total { get; set; }

        [StringLength(250)]
        public string? TermsAndCondition { get; set; }

        public bool IsActive { get; set; } = true;

        [Required(ErrorMessage = "At least one line item is required.")]
        [MinLength(1, ErrorMessage = "At least one line item is required.")]
        public List<RequestForQuotationItemLineItemsDTO> LineItems { get; set; }
            = new();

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
                //// 🔴 2. PAST START DATE TIME
                //if (item.StartDateTime < DateTime.Now)
                //{
                //    yield return new ValidationResult(
                //        "Start Date Time cannot be in the past.",
                //        new[] { nameof(item.StartDateTime) });
                //}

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

                //if (item.Amount <= 0)
                //{
                //    yield return new ValidationResult(
                //        "Amount must be greater than zero.",
                //        new[] { nameof(item.Amount) });
                //}
            }
        }
    }

    public class RequestForQuotationItemLineItemsDTO
    {
        public int RFQId { get; set; }

        [Required(ErrorMessage = "Product is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "Product is required.")]
        public int ProductId { get; set; }

        [Required(ErrorMessage = "Quantity is required.")]
        [Range(1, double.MaxValue, ErrorMessage = "Quantity must be greater than zero.")]
        public decimal Quantity { get; set; }

        [Required(ErrorMessage = "Unit Price is required.")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Unit Price must be greater than zero.")]
        public decimal UnitPrice { get; set; }

        public string UOM { get; set; } = string.Empty;
        public decimal Amount { get; set; }
    }

    public class PriceListDTO
    {
        public decimal UnitPrice { get; set; }
        public decimal Quantity { get; set; }
    }

}
