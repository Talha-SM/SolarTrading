using SolarTrading.DTOs;
using SolarTrading.Helpers;
using SolarTrading.Models;

namespace SolarTrading.Interfaces
{
    public interface ISalesQuotationRepo
    {
        Task<List<tblSalesQuotationHeader>> GetAllSalesQuotationAsync();
        Task<SalesQuotationHeaderDTO> GetSalesQuotationByIdAsync(int id);
        Task<bool> AddSalesQuotationAsync(SalesQuotationHeaderDTO dto);
        Task<(bool Success, string Message)> UpdateSalesQuotationAsync(int id, SalesQuotationHeaderDTO dto);
        Task<bool> ToggleStatusAsync(int id, bool isActive);
        Task<bool> SetStatusAsync(int rfqId, EStatus1 status);
    }
}
