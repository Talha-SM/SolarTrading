using Microsoft.EntityFrameworkCore;
using SolarTrading.DTOs;
using SolarTrading.Helpers;
using SolarTrading.Interfaces;
using SolarTrading.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SolarTrading.Repository
{
    public class BankRepo : IBankRepo
    {
        private readonly STSDbContext _db;

        public BankRepo(STSDbContext db)
        {
            _db = db;
        }

        public async Task<List<tblBank>> GetAllBanksAsync()
        {
            return await _db.Bank
                .OrderByDescending(b => b.BankId)
                .ToListAsync();
        }

    }
}
