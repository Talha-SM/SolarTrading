using Microsoft.EntityFrameworkCore;
using SolarTrading.DTOs;
using SolarTrading.Helpers;
using SolarTrading.Interfaces;
using SolarTrading.Models;

namespace SolarTrading.Repositories
{
    public class SalesQuotationRepo : ISalesQuotationRepo
    {
        private readonly STSDbContext _context;

        public SalesQuotationRepo(STSDbContext context)
        {
            _context = context;
        }

        public async Task<List<tblSalesQuotationHeader>> GetAllSalesQuotationAsync()
        {
            return await _context.SalesQuotationHeader
                .Include(x => x.CustomerMaster)
                .Include(x => x.SalesQuotationItem)
                .OrderByDescending(x => x.SQId)
                .ToListAsync();
        }


        public async Task<SalesQuotationHeaderDTO> GetSalesQuotationByIdAsync(int id)
        {
            var header = await _context.SalesQuotationHeader
                .FirstOrDefaultAsync(x => x.SQId == id);

            if (header == null) return null;

            var dto = new SalesQuotationHeaderDTO
            {
                SQId = header.SQId,
                ReferenceNo = header.ReferenceNo,
                CustomerId = header.CustomerId,
                QuotationDate = header.QuotationDate,
                Total = header.Total,
                TermsAndCondition = header.TermsAndCondition,
                IsActive = header.IsActive == EStatus1.Active,
                LineItems = await _context.SalesQuotationItem
                    .Where(li => li.SQId == id)
                    .Select(li => new SalesQuotationItemLineItemsDTO
                    {
                        SQId = li.SQId,
                        ProductId = li.ProductId,
                        Quantity = li.Quantity,
                        UnitPrice = li.UnitPrice,
                        UOM = li.UOM,
                        Amount = li.Amount
                    }).ToListAsync()
            };

            return dto;
        }

        public async Task<bool> AddSalesQuotationAsync(SalesQuotationHeaderDTO dto)
        {
            try
            {
                // ✅ Backend validation for negative values
                if (dto.LineItems.Any(li => li.Quantity < 1 || li.UnitPrice < 1))
                {
                    throw new InvalidOperationException("Quantity and Unit Price cannot be negative.");
                }

                var header = new tblSalesQuotationHeader
                {
                    CustomerId = dto.CustomerId,
                    QuotationDate = dto.QuotationDate,
                    Total = dto.LineItems.Sum(x => x.Quantity * x.UnitPrice), // calculate total here
                    TermsAndCondition = dto.TermsAndCondition,
                    CreatedDate = DateTime.Now,
                    CreatedBy = "Admin",
                    IsActive = EStatus1.Open
                };

                await _context.SalesQuotationHeader.AddAsync(header);
                await _context.SaveChangesAsync(); // SQId generated here

                // Add line items
                foreach (var li in dto.LineItems)
                {
                    var detail = new tblSalesQuotationItem
                    {
                        SQId = header.SQId,
                        ProductId = li.ProductId,
                        Quantity = li.Quantity,
                        UnitPrice = li.UnitPrice,
                        UOM = li.UOM = "PCs",
                        Amount = li.Quantity * li.UnitPrice
                    };
                    await _context.SalesQuotationItem.AddAsync(detail);
                }

                await _context.SaveChangesAsync();

                // Update reference number
                header.ReferenceNo = $"SQ-{header.SQId.ToString().PadLeft(5, '0')}";
                _context.SalesQuotationHeader.Update(header);
                await _context.SaveChangesAsync();

                dto.SQId = header.SQId;
                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"AddSalesQuotationAsync Error: {ex.Message}");
                return false;
            }
        }

        public async Task<(bool Success, string Message)> UpdateSalesQuotationAsync(int id, SalesQuotationHeaderDTO dto)
        {
            try
            {
                var header = await _context.SalesQuotationHeader
                    .FirstOrDefaultAsync(x => x.SQId == id);

                if (header == null)
                    return (false, "SQ record not found.");

                if (dto.LineItems.Any(li => li.Quantity < 0 || li.UnitPrice < 0))
                    return (false, "Quantity and Unit Price cannot be negative.");

                header.CustomerId = dto.CustomerId;
                header.QuotationDate = dto.QuotationDate;
                header.TermsAndCondition = dto.TermsAndCondition;
                header.Total = dto.LineItems.Sum(x => x.Quantity * x.UnitPrice);
                header.UpdatedDate = DateTime.Now;
                header.UpdatedBy = "System";

                foreach (var li in dto.LineItems)
                {
                    var existing = await _context.SalesQuotationItem
                        .FirstOrDefaultAsync(x => x.SQId == id && x.ProductId == li.ProductId);

                    decimal lineAmount = li.Quantity * li.UnitPrice;

                    if (existing != null)
                    {
                        existing.Quantity = li.Quantity;
                        existing.UnitPrice = li.UnitPrice;
                        existing.UOM = li.UOM;
                        existing.Amount = lineAmount;
                    }
                    else
                    {
                        await _context.SalesQuotationItem.AddAsync(new tblSalesQuotationItem
                        {
                            SQId = id,
                            ProductId = li.ProductId,
                            Quantity = li.Quantity,
                            UnitPrice = li.UnitPrice,
                            UOM = li.UOM,
                            Amount = lineAmount
                        });
                    }
                }

                await _context.SaveChangesAsync();
                return (true, "Updated successfully.");
            }
            catch (Exception ex)
            {
                return (false, $"Error: {ex.Message}");
            }
        }



        public async Task<bool> ToggleStatusAsync(int id, bool isActive)
        {
            try
            {
                var header = await _context.SalesQuotationHeader.FindAsync(id);
                if (header == null) return false;

                header.IsActive = isActive ? EStatus1.Active : EStatus1.Inactive;
                header.UpdatedDate = DateTime.Now;
                header.UpdatedBy = "System";

                _context.SalesQuotationHeader.Update(header);
                await _context.SaveChangesAsync();

                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"ToggleStatusAsync Error: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> SetStatusAsync(int sqId, EStatus1 status)
        {
            var sq = await _context.SalesQuotationHeader.FindAsync(sqId);
            if (sq == null) return false;

            sq.IsActive = status;
            sq.UpdatedDate = DateTime.Now;
            sq.UpdatedBy = "System";

            await _context.SaveChangesAsync();
            return true;
        }


    }
}
