using SolarTrading.Helpers;
using System.ComponentModel.DataAnnotations;

namespace SolarTrading.DTOs
{
    public class PurchaseOrderHeaderDTO
    {
        public int POId { get; set; }
        [StringLength(12)]
        public string ReferenceNo { get; set; } = string.Empty;
        public int VendorId { get; set; }
        public string? VendorName { get; set; }

        public int? RFQId { get; set; }
        public DateTime ConfirmationDate { get; set; }
        [Range(0, double.MaxValue)]
        public decimal? Discount { get; set; }
        [Range(0, double.MaxValue)]
        public decimal? Tax { get; set; }
        [Range(0, double.MaxValue)]
        public decimal Total { get; set; }
        [StringLength(250)]
        public string? TermsAndCondition { get; set; }
        public EStatus1 IsActive { get; set; }
        public List<PurchaseOrderItemLineItemsDTO> LineItems { get; set; } = new List<PurchaseOrderItemLineItemsDTO>();

    }
    public class PurchaseOrderItemLineItemsDTO
    {

        public int ProductId { get; set; }
        public int POId { get; set; }
        public decimal Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal Amount { get; set; }
    }
}
