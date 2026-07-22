using Microsoft.EntityFrameworkCore;
using SolarTrading.DTOs;
using SolarTrading.Helpers;
using SolarTrading.Interfaces;
using SolarTrading.Models;

namespace SolarTrading.Repositories
{
    public class PricelistRepo : IPricelistRepo
    {
        private readonly STSDbContext _context;

        public PricelistRepo(STSDbContext context)
        {
            _context = context;
        }

        public async Task<List<tblPricelistMaster>> GetAllPricelistsAsync()
        {
            return await _context.PricelistMaster
                .Include(p => p.VendorMaster)
                .Include(p => p.ProductMaster)
                .ToListAsync();
        }



        public async Task<PricelistMasterDTO> GetPricelistByIdAsync(int id)
        {
            var entity = await _context.PricelistMaster.FindAsync(id);
            if (entity == null) return null;

            return new PricelistMasterDTO
            {
                PricelistId = entity.PricelistId,
                PricelistCode = entity.PricelistCode,
                VendorId = entity.VendorId,
                ProductId = entity.ProductId,
                Quantity = entity.Quantity,
                UnitPrice = entity.UnitPrice,
                ValidateDate = entity.ValidateDate,
                Discount = entity.Discount,
                CreatedDate = entity.CreatedDate,
                CreatedBy = entity.CreatedBy,
                UpdatedDate = entity.UpdatedDate,
                UpdatedBy = entity.UpdatedBy,
                IsActive = entity.IsActive == EStatus1.Active
            };
        }

        public async Task<bool> AddPricelistAsync(PricelistMasterDTO dto)
        {
            var entity = new tblPricelistMaster
            {
                VendorId = dto.VendorId,
                ProductId = dto.ProductId,
                Quantity = dto.Quantity,
                UnitPrice = dto.UnitPrice,
                ValidateDate = dto.ValidateDate,
                Discount = dto.Discount,
                CreatedDate = DateTime.Now,
                CreatedBy = "Admin",
                IsActive = dto.IsActive ? EStatus1.Active : EStatus1.Inactive
            };

            await _context.PricelistMaster.AddAsync(entity);
            await _context.SaveChangesAsync();

            entity.PricelistCode = "PL-" + entity.PricelistId.ToString().PadLeft(5, '0');

            _context.PricelistMaster.Update(entity);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> UpdatePricelistAsync(int id, PricelistMasterDTO dto)
        {
            try
            {
                var entity = await _context.PricelistMaster.FindAsync(id);
                if (entity == null) return false;

                entity.VendorId = dto.VendorId;
                entity.ProductId = dto.ProductId;
                entity.Quantity = dto.Quantity;
                entity.UnitPrice = dto.UnitPrice;
                entity.ValidateDate = dto.ValidateDate;
                entity.Discount = dto.Discount;

                entity.UpdatedDate = DateTime.Now;
                entity.UpdatedBy = "Admin";
                entity.IsActive = dto.IsActive ? EStatus1.Active : EStatus1.Inactive;

                _context.PricelistMaster.Update(entity);
                await _context.SaveChangesAsync();

                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.Message);
                return false;
            }
        }

        public async Task<bool> ToggleStatusAsync(int id, bool isActive)
        {
            try
            {
                var entity = await _context.PricelistMaster.FindAsync(id);
                if (entity == null) return false;

                entity.IsActive = isActive ? EStatus1.Active : EStatus1.Inactive;
                entity.UpdatedDate = DateTime.Now;
                entity.UpdatedBy = "System";

                _context.PricelistMaster.Update(entity);
                await _context.SaveChangesAsync();

                return true;
            }
            catch
            {
                return false;
            }
        }
        public async Task<bool> DeletePricelistAsync(int id)
        {
            var pricelist = await _context.PricelistMaster.FindAsync(id);

            if (pricelist == null)
                return false;

            pricelist.IsActive = SolarTrading.Helpers.EStatus1.Inactive;

            _context.PricelistMaster.Update(pricelist);
            await _context.SaveChangesAsync();

            return true;
        }
    }
}