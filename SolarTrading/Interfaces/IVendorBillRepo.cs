using SolarTrading.DTOs;
using SolarTrading.Helpers;
using SolarTrading.Models;

namespace SolarTrading.Interfaces
{
    public interface IVendorBillRepo
    {
        Task<List<tblVendorBillHeader>> GetAllVendorBillsAsync();
        Task<VendorBillHeaderDTO> GetVendorBillByIdAsync(int id);
        Task<bool> AddVendorBillAsync(VendorBillHeaderDTO dto);
        Task<(bool Success, string Message)> UpdateVendorBillAsync(int id, VendorBillHeaderDTO dto);
        Task<bool> ToggleStatusAsync(int id, int isActive);
        Task<bool> SetStatusAsync(int grId, EStatus1 status);
    }
}
