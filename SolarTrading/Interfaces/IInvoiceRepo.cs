using SolarTrading.DTOs;
using SolarTrading.Helpers;
using SolarTrading.Models;

namespace SolarTrading.Interfaces
{
    public interface IInvoiceRepo
    {
        Task<List<tblInvoiceHeader>> GetAllInvoicesAsync();
        Task<InvoiceDTO> GetInvoiceByIdAsync(int id);
        Task<bool> AddInvoiceAsync(InvoiceDTO dto);
        Task<(bool Success, string Message)> UpdateInvoiceAsync(int id, InvoiceDTO dto);
        Task<bool> ToggleStatusAsync(int id, int isActive);
        Task<bool> SetStatusAsync(int grId, EStatus1 status);
    }
}
