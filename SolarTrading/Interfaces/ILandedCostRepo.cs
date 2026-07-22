using SolarTrading.DTOs;
using SolarTrading.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SolarTrading.Interfaces
{
    public interface ILandedCostRepo
    {
        Task<List<tblLandedCostHeader>> GetAllLandedCostsAsync();
        Task<LandedCostDTO> GetLandedCostByIdAsync(int id);
        Task<bool> AddLandedCostAsync(LandedCostDTO dto);
        Task<bool> UpdateLandedCostAsync(int id, LandedCostDTO dto);
        Task<bool> ToggleStatusAsync(int id, int isActive);
    }

}
