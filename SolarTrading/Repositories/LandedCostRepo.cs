using Microsoft.EntityFrameworkCore;
using SolarTrading.DTOs;
using SolarTrading.Helpers;
using SolarTrading.Interfaces;
using SolarTrading.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SolarTrading.Repositories
{
    public class LandedCostRepo : ILandedCostRepo
    {
        private readonly STSDbContext _context;

        public LandedCostRepo(STSDbContext context)
        {
            _context = context;
        }

        // Get all Landed Costs
        public async Task<List<tblLandedCostHeader>> GetAllLandedCostsAsync()
        {
            return await _context.LandedCostHeader
                .Include(lc => lc.LandedCostItem) // Include line items
                .ToListAsync();
        }

        // Get Landed Cost by Id
        public async Task<LandedCostDTO> GetLandedCostByIdAsync(int id)
        {
            var header = await _context.LandedCostHeader
                .Include(lc => lc.LandedCostItem)
                .FirstOrDefaultAsync(lc => lc.LandedCostId == id);

            if (header == null) return null;

            return new LandedCostDTO
            {
                LandedCostId = header.LandedCostId,
                CostDate = header.CostDate,
                GRId = header.GRId,
                LineItems = header.LandedCostItem?.Select(li => new LandedCostItemLineItemsDTO
                {
                    LandedCostHeader = li.LandedCostId,
                    ProductId = li.ProductId,
                    Cost = li.Cost
                }).ToList() ?? new List<LandedCostItemLineItemsDTO>(),
                IsActive = (int)header.IsActive
            };
        }

        // Add new Landed Cost
        public async Task<bool> AddLandedCostAsync(LandedCostDTO dto)
        {
            try
            {
                var header = new tblLandedCostHeader
                {
                    CostDate = dto.CostDate,
                    GRId = dto.GRId,
                    IsActive = EStatus1.Active,
                    CreatedDate = DateTime.Now,
                    CreatedBy = "Admin"
                };

                await _context.LandedCostHeader.AddAsync(header);
                await _context.SaveChangesAsync();

                foreach (var li in dto.LineItems)
                {
                    var item = new tblLandedCostItem
                    {
                        LandedCostId = header.LandedCostId,
                        ProductId = li.ProductId,
                        Cost = li.Cost
                    };

                    await _context.LandedCostItem.AddAsync(item);
                }

                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"AddLandedCostAsync Error: {ex.Message}");
                return false;
            }
        }

        // Update existing Landed Cost
        public async Task<bool> UpdateLandedCostAsync(int id, LandedCostDTO dto)
        {
            try
            {
                var header = await _context.LandedCostHeader
                    .Include(lc => lc.LandedCostItem)
                    .FirstOrDefaultAsync(lc => lc.LandedCostId == id);

                if (header == null) return false;

                header.CostDate = dto.CostDate;
                header.GRId = dto.GRId;
                header.IsActive = dto.IsActive != 0 ? (EStatus1)dto.IsActive : header.IsActive;
                header.UpdatedDate = DateTime.Now;
                header.UpdatedBy = "Admin";

                // Update/Add line items
                foreach (var li in dto.LineItems)
                {
                    var existing = header.LandedCostItem.FirstOrDefault(x => x.ProductId == li.ProductId);

                    if (existing != null)
                        existing.Cost = li.Cost;
                    else
                        await _context.LandedCostItem.AddAsync(new tblLandedCostItem
                        {
                            LandedCostId = header.LandedCostId,
                            ProductId = li.ProductId,
                            Cost = li.Cost
                        });
                }

                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"UpdateLandedCostAsync Error: {ex.Message}");
                return false;
            }
        }

        // Toggle status
        public async Task<bool> ToggleStatusAsync(int id, int isActive)
        {
            try
            {
                var header = await _context.LandedCostHeader.FindAsync(id);
                if (header == null) return false;

                header.IsActive = (EStatus1)isActive;
                header.UpdatedDate = DateTime.Now;
                header.UpdatedBy = "System";

                _context.LandedCostHeader.Update(header);
                await _context.SaveChangesAsync();

                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"ToggleStatusAsync Error: {ex.Message}");
                return false;
            }
        }
    }
}
