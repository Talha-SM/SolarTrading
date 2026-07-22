using SolarTrading.DTOs;
using SolarTrading.Helpers;
using SolarTrading.Models;

namespace SolarTrading.Interfaces
{
    public interface ISalesOrderRepo
    {
        Task<List<tblSalesOrderHeader>> GetAllSalesOrderAsync();
        Task<SalesOrderHeaderDTO> GetSalesOrderByIdAsync(int id);
        Task<bool> AddSalesOrderAsync(SalesOrderHeaderDTO dto);
        Task<(bool Success, string Message)> UpdateSalesOrderAsync(int id, SalesOrderHeaderDTO dto);
        Task<bool> ToggleStatusAsync(int id, bool isActive);
        Task<bool> SetStatusAsync(int poId, EStatus1 status);
        Task<List<SalesOrderHeaderDTO>> GetPostedSalesOrdersAsync();
    }
}
