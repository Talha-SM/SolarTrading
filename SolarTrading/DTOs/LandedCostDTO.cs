using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SolarTrading.DTOs
{
    public class LandedCostDTO
    {
        public int LandedCostId { get; set; }

        [Required]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:MM/dd/yyyy}", ApplyFormatInEditMode = true)]
        public DateTime CostDate { get; set; }

        [Required]
        public int GRId { get; set; }

        public int IsActive { get; set; } 

        [Required]
        [MinLength(1, ErrorMessage = "At least one line item is required.")]
        public List<LandedCostItemLineItemsDTO> LineItems { get; set; } = new List<LandedCostItemLineItemsDTO>();
    }

    public class LandedCostItemLineItemsDTO
    {
        public int? LandedCostHeader { get; set; } 

        [Required(ErrorMessage = "ProductId is required.")]
        public int ProductId { get; set; }

        [Required(ErrorMessage = "Cost is required.")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Cost must be greater than zero.")]
        public decimal Cost { get; set; }
    }
}
