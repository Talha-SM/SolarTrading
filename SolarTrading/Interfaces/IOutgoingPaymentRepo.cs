using SolarTrading.DTOs;
using SolarTrading.Helpers;
using SolarTrading.Models;

namespace SolarTrading.Interfaces
{
    public interface IOutgoingPaymentRepo
    {
        Task<List<tblOutgoingPayment>> GetAllPaymentsAsync();
        Task<OutgoingPaymentDTO> GetPaymentByIdAsync(int id);
        Task<bool> AddPaymentAsync(OutgoingPaymentDTO dto);
        Task<(bool Success, string Message)> UpdatePaymentAsync(int id, OutgoingPaymentDTO dto);
        Task<bool> ToggleStatusAsync(int id, int isActive);
        Task<bool> SetStatusAsync(int grId, EStatus1 status);
    }
}
