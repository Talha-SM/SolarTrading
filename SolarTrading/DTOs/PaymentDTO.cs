using System;
using System.ComponentModel.DataAnnotations;

namespace SolarTrading.DTOs
{
    public class PaymentDTO
    {
        public int PaymentId { get; set; }

        [Required(ErrorMessage = "Journal is required.")]
        [MaxLength(100, ErrorMessage = "Journal cannot exceed 100 characters.")]
        public string Journal { get; set; } = null!;

        [Required(ErrorMessage = "BankId is required.")]
        public int BankId { get; set; }

        [Required(ErrorMessage = "PaymentMethod is required.")]
        [MaxLength(50, ErrorMessage = "PaymentMethod cannot exceed 50 characters.")]
        public string PaymentMethod { get; set; } = null!;

        [Required(ErrorMessage = "PaymentDate is required.")]

        public DateTime PaymentDate { get; set; }

        [Required(ErrorMessage = "InvoiceId is required.")]
        public int InvoiceId { get; set; }

        [Required(ErrorMessage = "Amount is required.")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Amount must be greater than zero.")]
        public decimal Amount { get; set; }
        public bool IsEditable { get; set; }
        public int IsActive { get; set; } 
    }
}
