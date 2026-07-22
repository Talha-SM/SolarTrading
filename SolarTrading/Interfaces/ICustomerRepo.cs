using SolarTrading.DTOs;
using SolarTrading.Models;

namespace SolarTrading.Interfaces
{
    public interface ICustomerRepo
    {
        Task<List<tblCustomerMaster>> GetAllCustomerAsync();
        Task<CustomerMasterDTO> GetCustomerByIdAsync(int id);
        Task<bool> AddCustomerAsync(CustomerMasterDTO dto);
        Task<bool> UpdateCustomerAsync(int id, CustomerMasterDTO dto);
        Task<bool> ToggleStatusAsync(int id, bool isActive);
        Task<bool> DeleteCustomerAsync(int id);
    }
}
