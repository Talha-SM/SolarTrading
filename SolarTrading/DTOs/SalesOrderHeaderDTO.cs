using SolarTrading.Helpers;
using System.ComponentModel.DataAnnotations;

namespace SolarTrading.DTOs
{
    public class SalesOrderHeaderDTO
    {
        public int SOId { get; set; }
        [StringLength(12)]
        public string ReferenceNo { get; set; } = string.Empty;
        public int CustomerId { get; set; }
        public int? SQId { get; set; }
        public DateTime OrderDate { get; set; }

        [Range(0, double.MaxValue)]
        public decimal Total { get; set; }

        [StringLength(250)]
        public string? TermsAndCondition { get; set; }
        public EStatus1 IsActive { get; set; }
        public List<SalesOrderItemLineItemsDTO> LineItems { get; set; } = new List<SalesOrderItemLineItemsDTO>();

    }
    public class SalesOrderItemLineItemsDTO
    {

        public int ProductId { get; set; }
        public int SOId { get; set; }
        public decimal Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal Amount { get; set; }
    }
}
