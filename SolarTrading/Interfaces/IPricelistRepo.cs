using SolarTrading.DTOs;
using SolarTrading.Models;

namespace SolarTrading.Interfaces
{
    public interface IPricelistRepo
    {
        Task<List<tblPricelistMaster>> GetAllPricelistsAsync();
        Task<PricelistMasterDTO> GetPricelistByIdAsync(int id);
        Task<bool> AddPricelistAsync(PricelistMasterDTO dto);
        Task<bool> UpdatePricelistAsync(int id, PricelistMasterDTO dto);
        Task<bool> ToggleStatusAsync(int id, bool isActive);
        Task<bool> DeletePricelistAsync(int id);
    }
}
