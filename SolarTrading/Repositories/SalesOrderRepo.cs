using Microsoft.EntityFrameworkCore;
using SolarTrading.DTOs;
using SolarTrading.Helpers;
using SolarTrading.Interfaces;
using SolarTrading.Models;

namespace SolarTrading.Repositories
{
    public class SalesOrderRepo : ISalesOrderRepo
    {
        private readonly STSDbContext _context;

        public SalesOrderRepo(STSDbContext context)
        {
            _context = context;
        }

        public async Task<List<tblSalesOrderHeader>> GetAllSalesOrderAsync()
        {
            return await _context.SalesOrderHeader
                .Include(x => x.CustomerMaster)      // 🔥 Customer load karega
                .Include(x => x.SalesQuotationHeader)
                .OrderByDescending(x => x.SOId)
                .ToListAsync();
        }

        public async Task<SalesOrderHeaderDTO> GetSalesOrderByIdAsync(int id)
        {
            var header = await _context.SalesOrderHeader
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.SOId == id);

            if (header == null) return null;

            var dto = new SalesOrderHeaderDTO
            {
                SOId = header.SOId,
                ReferenceNo = header.ReferenceNo,
                CustomerId = header.CustomerId,
                SQId = header.SQId,
                OrderDate = header.OrderDate,
                Total = header.Total,
                TermsAndCondition = header.TermsAndCondition,
                IsActive = header.IsActive,

                LineItems = await _context.SalesOrderItem
                .Where(li => li.SOId == id)
                .Select(li => new SalesOrderItemLineItemsDTO
                {
                    SOId = li.SOId,
                    ProductId = li.ProductId,
                    Quantity = li.Quantity,
                    UnitPrice = li.UnitPrice,
                    Amount = li.Amount
                })
                .AsNoTracking()
                .ToListAsync()

            };

            return dto;
        }

        public async Task<bool> AddSalesOrderAsync(SalesOrderHeaderDTO dto)
        {
            try
            {

                if (dto.LineItems.Any(li => li.Quantity < 1 || li.UnitPrice < 1))
                {
                    throw new InvalidOperationException("Quantity and Unit Price cannot be negative.");
                }

                if (dto.SQId.HasValue)
                {
                    var sq = await _context.SalesQuotationHeader
                        .Include(r => r.SalesQuotationItem)
                        .FirstOrDefaultAsync(r => r.SQId == dto.SQId.Value);

                    if (sq == null)
                        throw new InvalidOperationException("Invalid sq.");

                    if (sq.IsActive == EStatus1.Paid)
                        throw new InvalidOperationException("sq already closed.");

                    // HARD OVERRIDE (security)
                    dto.CustomerId = sq.CustomerId;
                    dto.Total = sq.Total;
                }


                var header = new tblSalesOrderHeader
                {
                    CustomerId = dto.CustomerId,
                    SQId = dto.SQId,
                    OrderDate = dto.OrderDate,
                    Total = dto.LineItems.Sum(x => x.Quantity * x.UnitPrice),
                    TermsAndCondition = dto.TermsAndCondition,
                    CreatedDate = DateTime.Now,
                    CreatedBy = "Admin",
                    IsActive = EStatus1.Posted // CONFIRMED PO

                };

                await _context.SalesOrderHeader.AddAsync(header);
                await _context.SaveChangesAsync(); // SOId generated here

                foreach (var li in dto.LineItems)
                {
                    var detail = new tblSalesOrderItem
                    {
                        SOId = header.SOId,
                        ProductId = li.ProductId,
                        Quantity = li.Quantity,
                        UnitPrice = li.UnitPrice,
                        Amount = li.Quantity * li.UnitPrice
                    };

                    await _context.SalesOrderItem.AddAsync(detail);
                }

                await _context.SaveChangesAsync();

                header.ReferenceNo = $"SO-{header.SOId.ToString().PadLeft(5, '0')}";
                _context.SalesOrderHeader.Update(header);


                if (dto.SQId.HasValue)
                {
                    var sq = await _context.SalesQuotationHeader
                        .FirstOrDefaultAsync(r => r.SQId == dto.SQId.Value);

                    if (sq.IsActive == EStatus1.SaleOrder)
                        throw new InvalidOperationException("SO already created for this sq.");


                    if (sq != null)
                    {
                        sq.IsActive = EStatus1.SaleOrder;
                        _context.SalesQuotationHeader.Update(sq);
                    }
                }

                // ✅ Increment Customer Saless
                var customer = await _context.CustomerMaster
                    .FirstOrDefaultAsync(v => v.CustomerId == dto.CustomerId);

                if (customer != null)
                {
                    customer.Sales = (customer.Sales ?? 0) + 1;
                    _context.CustomerMaster.Update(customer);
                }

                await _context.SaveChangesAsync();

                dto.SOId = header.SOId;

                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(
                    $"AddSalesOrderAsync Error: {ex.Message}"
                );
                return false;
            }
        }



        public async Task<(bool Success, string Message)> UpdateSalesOrderAsync(int id, SalesOrderHeaderDTO dto)
        {
            try
            {
                var header = await _context.SalesOrderHeader
                    .FirstOrDefaultAsync(x => x.SOId == id);

                if (header == null)
                    return (false, "SO record not found.");

                if (header.IsActive != EStatus1.Posted)
                    return (false, "This SO is already Posted and cannot be edited.");

                if (dto.LineItems.Any(li => li.Quantity < 0 || li.UnitPrice < 0))
                    return (false, "Quantity and Unit Price cannot be negative.");

                header.CustomerId = dto.CustomerId;
                header.SQId = dto.SQId;
                header.OrderDate = dto.OrderDate;
                header.Total = dto.LineItems.Sum(x => x.Quantity * x.UnitPrice);
                header.TermsAndCondition = dto.TermsAndCondition;
                //header.IsActive = dto.IsActive;
                header.UpdatedDate = DateTime.Now;
                header.UpdatedBy = "System";

                foreach (var li in dto.LineItems)
                {
                    var existing = await _context.SalesOrderItem
                        .FirstOrDefaultAsync(x => x.SOId == id && x.ProductId == li.ProductId);

                    decimal lineAmount = li.Quantity * li.UnitPrice;

                    if (existing != null)
                    {
                        existing.Quantity = li.Quantity;
                        existing.UnitPrice = li.UnitPrice;
                        existing.Amount = lineAmount;
                    }
                    else
                    {
                        var newLine = new tblSalesOrderItem
                        {
                            SOId = id,
                            ProductId = li.ProductId,
                            Quantity = li.Quantity,
                            UnitPrice = li.UnitPrice,
                            Amount = lineAmount
                        };

                        await _context.SalesOrderItem.AddAsync(newLine);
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
                var header = await _context.SalesOrderHeader.FindAsync(id);
                if (header == null) return false;

                header.IsActive = isActive ? EStatus1.Active : EStatus1.Inactive;
                header.UpdatedDate = DateTime.Now;
                header.UpdatedBy = "System";

                _context.SalesOrderHeader.Update(header);
                await _context.SaveChangesAsync();

                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> SetStatusAsync(int soId, EStatus1 status)
        {
            var so = await _context.SalesOrderHeader.FindAsync(soId);
            if (so == null) return false;

            so.IsActive = status;
            so.UpdatedDate = DateTime.Now;
            so.UpdatedBy = "System";

            _context.SalesOrderHeader.Update(so);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<List<SalesOrderHeaderDTO>> GetPostedSalesOrdersAsync()
        {
            return await _context.SalesOrderHeader
                .Where(x => x.IsActive == EStatus1.Posted)
                .Select(x => new SalesOrderHeaderDTO
                {
                    SOId = x.SOId,
                    ReferenceNo = x.ReferenceNo, // 🔥 REQUIRED
                    CustomerId = x.CustomerId,
                    OrderDate = x.OrderDate
                })
                .ToListAsync();
        }
    }
}
