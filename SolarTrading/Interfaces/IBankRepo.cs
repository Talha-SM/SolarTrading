using SolarTrading.DTOs;
using SolarTrading.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SolarTrading.Interfaces
{
    public interface IBankRepo
    {
        Task<List<tblBank>> GetAllBanksAsync();
        //Task<BankDTO> GetBankByIdAsync(int id);
        //Task<bool> AddBankAsync(BankDTO dto);
        //Task<bool> UpdateBankAsync(int id, BankDTO dto);
        //Task<bool> ToggleStatusAsync(int id, bool isActive);
    }
}
