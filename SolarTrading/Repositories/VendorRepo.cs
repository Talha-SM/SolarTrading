using Microsoft.EntityFrameworkCore;
using SolarTrading.DTOs;
using SolarTrading.Helpers;
using SolarTrading.Interfaces;
using SolarTrading.Models;

namespace SolarTrading.Repositories
{
    public class VendorRepo : IVendorRepo
    {
        private readonly STSDbContext _context;

        public VendorRepo(STSDbContext context)
        {
            _context = context;
        }

        public async Task<List<tblVendorMaster>> GetAllVendorAsync()
        {
            return await _context.VendorMaster
                .OrderByDescending(x => x.VendorId)
                .ToListAsync();
        }

        public async Task<VendorMasterDTO> GetVendorByIdAsync(int id)
        {
            var vendor = await _context.VendorMaster.FindAsync(id);
            if (vendor == null) return null;

            return new VendorMasterDTO
            {
                VendorId = vendor.VendorId,
                VendorCode = vendor.VendorCode,
                VendorName = vendor.VendorName,
                Country = vendor.Country,
                Address = vendor.Address,
                CNIC = vendor.CNIC,
                Phone = vendor.Phone,
                Email = vendor.Email,
                BankName = vendor.BankName,
                AccountNo = vendor.AccountNo,
                Currency = vendor.Currency,
                Purchases = vendor.Purchases,
                Invoices = vendor.Invoices,
                IsActive = vendor.IsActive == EStatus1.Active
            };
        }

        public async Task<bool> AddVendorAsync(VendorMasterDTO dto)
        {
            try
            {
                var entity = new tblVendorMaster
                {
                    VendorName = dto.VendorName,
                    Country = dto.Country,
                    Address = dto.Address,
                    CNIC = dto.CNIC,
                    Phone = dto.Phone,
                    Email = dto.Email,
                    BankName = dto.BankName,
                    AccountNo = dto.AccountNo,
                    Currency = dto.Currency,
                    Purchases =  dto.Purchases ,
                    Invoices =  dto.Invoices  ,
                    IsActive = dto.IsActive ? EStatus1.Active : EStatus1.Remove,
                    CreatedDate = DateTime.Now,
                    CreatedBy = "Admin"
                };

                await _context.VendorMaster.AddAsync(entity);
                await _context.SaveChangesAsync();

                // Generate VendorCode if needed
                entity.VendorCode = $"VEN-{entity.VendorId.ToString().PadLeft(5, '0')}";
                _context.VendorMaster.Update(entity);
                await _context.SaveChangesAsync();

                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> UpdateVendorAsync(int id, VendorMasterDTO dto)
        {
            try
            {
                var vendor = await _context.VendorMaster.FindAsync(id);
                if (vendor == null) return false;

                vendor.VendorName = dto.VendorName;
                vendor.Country = dto.Country;
                vendor.Address = dto.Address;
                vendor.CNIC = dto.CNIC;
                vendor.Phone = dto.Phone;
                vendor.Email = dto.Email;
                vendor.BankName = dto.BankName;
                vendor.AccountNo = dto.AccountNo;
                vendor.Currency = dto.Currency;
                vendor.Purchases = dto.Purchases;
                vendor.Invoices = dto.Invoices;
                vendor.IsActive = dto.IsActive ? EStatus1.Active : EStatus1.Remove;
                vendor.UpdatedDate = DateTime.Now;
                vendor.UpdatedBy = "System";

                _context.VendorMaster.Update(vendor);
                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> ToggleStatusAsync(int id, bool isActive)
        {
            try
            {
                var vendor = await _context.VendorMaster.FindAsync(id);
                if (vendor == null) return false;

                vendor.IsActive = isActive ? EStatus1.Active : EStatus1.Remove;
                vendor.UpdatedDate = DateTime.Now;
                vendor.UpdatedBy = "System";

                _context.VendorMaster.Update(vendor);
                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }
        public async Task<bool> DeleteVendorAsync(int id)
        {
            var vendor = await _context.VendorMaster.FindAsync(id);

            if (vendor == null)
                return false;

            vendor.IsActive = SolarTrading.Helpers.EStatus1.Remove;

            _context.VendorMaster.Update(vendor);
            await _context.SaveChangesAsync();

            return true;
        }
    }
}
