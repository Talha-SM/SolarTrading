using SolarTrading.DTOs;
using SolarTrading.Helpers;
using SolarTrading.Models;

namespace SolarTrading.Interfaces
{
    public interface IPaymentRepo
    {
        Task<List<tblPayment>> GetAllPaymentsAsync();
        Task<PaymentDTO> GetPaymentByIdAsync(int id);
        Task<bool> AddPaymentAsync(PaymentDTO dto);
        Task<(bool Success, string Message)> UpdatePaymentAsync(int id, PaymentDTO dto);
        Task<bool> ToggleStatusAsync(int id, int isActive);
        Task<bool> SetStatusAsync(int grId, EStatus1 status);
    }
}
