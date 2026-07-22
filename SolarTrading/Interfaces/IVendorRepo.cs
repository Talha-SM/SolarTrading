using SolarTrading.DTOs;
using SolarTrading.Models;

namespace SolarTrading.Interfaces
{
    public interface IVendorRepo
    {
        Task<List<tblVendorMaster>> GetAllVendorAsync();
        Task<VendorMasterDTO> GetVendorByIdAsync(int id);
        Task<bool> AddVendorAsync(VendorMasterDTO dto);
        Task<bool> UpdateVendorAsync(int id, VendorMasterDTO dto);
        Task<bool> ToggleStatusAsync(int id, bool isActive);
        Task<bool> DeleteVendorAsync(int id);
    }
}
