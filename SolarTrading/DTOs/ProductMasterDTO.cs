using System.ComponentModel.DataAnnotations;

namespace SolarTrading.DTOs
{

    public class ProductMasterDTO : IValidatableObject
    {
        public int ProductId { get; set; }

        [StringLength(12)]
        public string ProductCode { get; set; } = string.Empty;

        [Required, StringLength(100)]
        public string ProductName { get; set; }

        [StringLength(200)]
        public string? ProductDescription { get; set; }

        public string? ProductCategory { get; set; }   


        [Required]
        public string ProductType { get; set; }

        [Range(0, int.MaxValue)]
        public int In { get; set; } = 0;

        [Range(0, int.MaxValue)]
        public int Out { get; set; } = 0;


        [Required, StringLength(10)]
        public string UOM { get; set; } = string.Empty;

        [Range(0, double.MaxValue)]
        public decimal? CostPrice { get; set; }

        [Range(0, double.MaxValue)]
        public decimal? SalePrice { get; set; }

        [StringLength(10)]
        public string? Currency { get; set; } = "PKR";

        [Range(0, int.MaxValue)]
        public int QuantityOnHand { get; set; } = 0;

        [Range(0, int.MaxValue)]
        public int? ReorderLevel { get; set; } = 0;

        public bool CanBePurchased { get; set; } = true;

        public bool CanBeSold { get; set; } = true;
        public bool IsLandedCost { get; set; } 

        public bool IsActive { get; set; } = true;

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (ProductType == "Product" && string.IsNullOrWhiteSpace(ProductCategory))
            {
                yield return new ValidationResult(
                    "Product Category is required when Product Type is Product.",
                    new[] { nameof(ProductCategory) }
                );
            }
        }
    }
}
