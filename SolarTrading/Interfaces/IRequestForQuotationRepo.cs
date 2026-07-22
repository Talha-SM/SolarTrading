using SolarTrading.DTOs;
using SolarTrading.Helpers;
using SolarTrading.Models;

namespace SolarTrading.Interfaces
{
    public interface IRequestForQuotationRepo
    {
        Task<List<tblRequestForQuotationHeader>> GetAllRequestForQuotationAsync();
        Task<RequestForQuotationHeaderDTO> GetRequestForQuotationByIdAsync(int id);
        Task<bool> AddRequestForQuotationAsync(RequestForQuotationHeaderDTO dto);
        Task<(bool Success, string Message)> UpdateRequestForQuotationAsync(int id, RequestForQuotationHeaderDTO dto);
        Task<bool> ToggleStatusAsync(int id, bool isActive);
        Task<bool> SetStatusAsync(int rfqId, EStatus1 status);
        Task<PriceListDTO?> GetPriceAsync(int vendorId, int productId);
    }
}
