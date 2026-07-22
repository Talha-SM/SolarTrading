using SolarTrading.Helpers;
using System.ComponentModel.DataAnnotations;

namespace SolarTrading.DTOs
{
    public class InvoiceDTO : IValidatableObject
    {
        public int InvId { get; set; }

        [StringLength(20)]
        public string ReferenceNo { get; set; } = string.Empty;

        [Required(ErrorMessage = "Invoice Date is required")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime InvoiceDate { get; set; }

        [Required(ErrorMessage = "Delivery Date is required")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime DeliveryDate { get; set; }

        [Required(ErrorMessage = "Customer Name is required")]
        public int CustomerId { get; set; }

        [Required(ErrorMessage = "SOId is required")]
        public int SOId { get; set; }

        [Required]
        [Range(0, double.MaxValue)]
        public decimal Total { get; set; }

        public EStatus1 IsActive { get; set; }
        public bool IsPaid { get; set; }

        [Required]
        [MinLength(1, ErrorMessage = "At least one line item is required.")]
        public List<InvoiceItemDTO> LineItems { get; set; } = new();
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
    public class InvoiceItemDTO
    {
        public int ProductId { get; set; }
        public decimal Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal Amount { get; set; }
    }
}
