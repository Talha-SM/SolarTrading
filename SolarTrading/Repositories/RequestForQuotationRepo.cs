using Microsoft.EntityFrameworkCore;
using SolarTrading.DTOs;
using SolarTrading.Helpers;
using SolarTrading.Interfaces;
using SolarTrading.Models;

namespace SolarTrading.Repositories
{
    public class RequestForQuotationRepo : IRequestForQuotationRepo
    {
        private readonly STSDbContext _context;

        public RequestForQuotationRepo(STSDbContext context)
        {
            _context = context;
        }

        public async Task<List<tblRequestForQuotationHeader>> GetAllRequestForQuotationAsync()
        {
            return await _context.RequestForQuotationHeader
                .Include(x => x.VendorMaster)      
                .Include(x => x.RequestForQuotationItem)
                .OrderByDescending(x => x.RFQId)
                .ToListAsync();
        }


        public async Task<RequestForQuotationHeaderDTO> GetRequestForQuotationByIdAsync(int id)
        {
            var header = await _context.RequestForQuotationHeader
                .FirstOrDefaultAsync(x => x.RFQId == id);

            if (header == null) return null;

            var dto = new RequestForQuotationHeaderDTO
            {
                RFQId = header.RFQId,
                ReferenceNo = header.ReferenceNo,
                VendorId = header.VendorId,
                OrderDeadline = header.OrderDeadline,
                Total = header.Total,
                TermsAndCondition = header.TermsAndCondition,
                IsActive = header.IsActive == EStatus1.Active,
                LineItems = await _context.RequestForQuotationItem
                    .Where(li => li.RFQId == id)
                    .Select(li => new RequestForQuotationItemLineItemsDTO
                    {
                        RFQId = li.RFQId,
                        ProductId = li.ProductId,
                        Quantity = li.Quantity,
                        UnitPrice = li.UnitPrice,
                        UOM = li.UOM,
                        Amount = li.Amount
                    }).ToListAsync()
            };

            return dto;
        }

        public async Task<bool> AddRequestForQuotationAsync(RequestForQuotationHeaderDTO dto)
        {
            try
            {
                var header = new tblRequestForQuotationHeader
                {
                    VendorId = dto.VendorId,
                    OrderDeadline = dto.OrderDeadline,
                    Total = dto.LineItems.Sum(x => x.Quantity * x.UnitPrice),
                    TermsAndCondition = dto.TermsAndCondition,
                    CreatedDate = DateTime.Now,
                    CreatedBy = "Admin",
                    IsActive = EStatus1.Open
                };

                await _context.RequestForQuotationHeader.AddAsync(header);
                await _context.SaveChangesAsync();

                foreach (var li in dto.LineItems)
                {
                    var detail = new tblRequestForQuotationItem
                    {
                        RFQId = header.RFQId,
                        ProductId = li.ProductId,
                        Quantity = li.Quantity,
                        UnitPrice = li.UnitPrice,
                        UOM = "PCs",
                        Amount = li.Quantity * li.UnitPrice
                    };

                    await _context.RequestForQuotationItem.AddAsync(detail);
                }

                await _context.SaveChangesAsync();

                header.ReferenceNo = $"RFQ-{header.RFQId.ToString().PadLeft(5, '0')}";
                _context.RequestForQuotationHeader.Update(header);
                await _context.SaveChangesAsync();

                dto.RFQId = header.RFQId;
                return true;
            }
            catch (Exception ex)
            {
                // 🔥 THROW — don’t swallow error
                throw new InvalidOperationException(ex.Message);
            }
        }


        public async Task<(bool Success, string Message)> UpdateRequestForQuotationAsync(int id, RequestForQuotationHeaderDTO dto)
        {
            try
            {
                var header = await _context.RequestForQuotationHeader
                    .FirstOrDefaultAsync(x => x.RFQId == id);

                if (header == null)
                    return (false, "RFQ record not found.");

                //if (header.IsActive == EStatus1.Posted)
                //    return (false, "This RFQ is already COMPLETE and cannot be edited.");

                if (dto.LineItems.Any(li => li.Quantity < 0 || li.UnitPrice < 0))
                    return (false, "Quantity and Unit Price cannot be negative.");

                header.VendorId = dto.VendorId;
                header.OrderDeadline = dto.OrderDeadline;
                header.TermsAndCondition = dto.TermsAndCondition;
                header.Total = dto.LineItems.Sum(x => x.Quantity * x.UnitPrice);
                header.UpdatedDate = DateTime.Now;
                header.UpdatedBy = "System";

                foreach (var li in dto.LineItems)
                {
                    var existing = await _context.RequestForQuotationItem
                        .FirstOrDefaultAsync(x => x.RFQId == id && x.ProductId == li.ProductId);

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
                        await _context.RequestForQuotationItem.AddAsync(new tblRequestForQuotationItem
                        {
                            RFQId = id,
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
                var header = await _context.RequestForQuotationHeader.FindAsync(id);
                if (header == null) return false;

                header.IsActive = isActive ? EStatus1.Active : EStatus1.Inactive;
                header.UpdatedDate = DateTime.Now;
                header.UpdatedBy = "System";

                _context.RequestForQuotationHeader.Update(header);
                await _context.SaveChangesAsync();

                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"ToggleStatusAsync Error: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> SetStatusAsync(int rfqId, EStatus1 status)
        {
            var rfq = await _context.RequestForQuotationHeader.FindAsync(rfqId);
            if (rfq == null) return false;

            rfq.IsActive = status;
            rfq.UpdatedDate = DateTime.Now;
            rfq.UpdatedBy = "System";

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<PriceListDTO?> GetPriceAsync(int vendorId, int productId)
        {
            return await _context.PricelistMaster
                .Where(x =>
                    x.VendorId == vendorId &&
                    x.ProductId == productId &&
                    x.IsActive == EStatus1.Active)
                .Select(x => new PriceListDTO
                {
                    UnitPrice = x.UnitPrice,
                    Quantity = x.Quantity
                })
                .FirstOrDefaultAsync();
        }


    }
}
