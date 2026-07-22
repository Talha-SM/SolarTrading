using SolarTrading.DTOs;
using SolarTrading.Helpers;
using SolarTrading.Models;

namespace SolarTrading.Interfaces
{
    public interface IGoodsReceiptRepo
    {
        Task<List<tblGoodsReceiptHeader>> GetAllGoodsReceiptAsync();
        Task<GoodsReceiptHeaderDTO> GetGoodsReceiptByIdAsync(int id);
        Task<bool> AddGoodsReceiptAsync(GoodsReceiptHeaderDTO dto);
        Task<(bool Success, string Message)> UpdateGoodsReceiptAsync(int id, GoodsReceiptHeaderDTO dto);
        Task<bool> ToggleStatusAsync(int id, bool isActive);
        Task<bool> SetStatusAsync(int grId, EStatus1 status);
    }
}
