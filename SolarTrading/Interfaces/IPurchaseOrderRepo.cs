using SolarTrading.DTOs;
using SolarTrading.Helpers;
using SolarTrading.Models;

namespace SolarTrading.Interfaces
{
    public interface IPurchaseOrderRepo
    {
        Task<List<tblPurchaseOrderHeader>> GetAllPurchaseOrderAsync();
        Task<PurchaseOrderHeaderDTO> GetPurchaseOrderByIdAsync(int id);
        Task<bool> AddPurchaseOrderAsync(PurchaseOrderHeaderDTO dto);
        Task<(bool Success, string Message)> UpdatePurchaseOrderAsync(int id, PurchaseOrderHeaderDTO dto);
        Task<bool> ToggleStatusAsync(int id, bool isActive);
        Task<bool> SetStatusAsync(int poId, EStatus1 status);
        Task<List<PurchaseOrderHeaderDTO>> GetPostedPurchaseOrdersAsync();
    }
}
