using SolarTrading.Helpers;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SolarTrading.Models
{
    [Table("Payment")]
    public class tblPayment
    {
        [Key]
        public int PaymentId { get; set; }

        public string Journal { get; set; } = null!;   

        public int BankId { get; set; }               
        public string PaymentMethod { get; set; } = null!; 

        public DateTime PaymentDate { get; set; }

        public int InvoiceId { get; set; }           

        public decimal Amount { get; set; }

        public EStatus1 IsActive { get; set; } 

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        public string? CreatedBy { get; set; }

        public DateTime? UpdatedDate { get; set; }

        public string? UpdatedBy { get; set; }


        [ForeignKey("InvoiceId")]
        public tblVendorBillHeader VendorBillHeader { get; set; }

        [ForeignKey("BankId")]
        public tblBank Bank { get; set; }
    }
}
