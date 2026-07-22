using Microsoft.EntityFrameworkCore;
using SolarTrading.DTOs;
using SolarTrading.Helpers;
using SolarTrading.Interfaces;
using SolarTrading.Models;

namespace SolarTrading.Repositories
{
    public class PurchaseOrderRepo : IPurchaseOrderRepo
    {
        private readonly STSDbContext _context;

        public PurchaseOrderRepo(STSDbContext context)
        {
            _context = context;
        }

        public async Task<List<tblPurchaseOrderHeader>> GetAllPurchaseOrderAsync()
        {
            return await _context.PurchaseOrderHeader
                .Include(x => x.Vendor)      // 🔥 Vendor load karega
                .Include(x => x.RequestForQuotationHeader) 
                .OrderByDescending(x => x.POId)
                .ToListAsync();
        }

        public async Task<PurchaseOrderHeaderDTO> GetPurchaseOrderByIdAsync(int id)
        {
            var header = await _context.PurchaseOrderHeader
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.POId == id);

            if (header == null) return null;

            var dto = new PurchaseOrderHeaderDTO
            {
                POId = header.POId,
                ReferenceNo = header.ReferenceNo,
                VendorId = header.VendorId,
                RFQId = header.RFQId,
                ConfirmationDate = header.ConfirmationDate,
                Discount = header.Discount,
                Tax = header.Tax,
                Total = header.Total,
                TermsAndCondition = header.TermsAndCondition,
                IsActive = header.IsActive,

                LineItems = await _context.PurchaseOrderItem
                .Where(li => li.POId == id)
                .Select(li => new PurchaseOrderItemLineItemsDTO
                {
                    POId = li.POId,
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

        public async Task<bool> AddPurchaseOrderAsync(PurchaseOrderHeaderDTO dto)
        {
            try
            {

                if (dto.LineItems.Any(li => li.Quantity < 1 || li.UnitPrice < 1))
                {
                    throw new InvalidOperationException("Quantity and Unit Price cannot be negative.");
                }

                if (dto.RFQId.HasValue)
                {
                    var rfq = await _context.RequestForQuotationHeader
                        .Include(r => r.RequestForQuotationItem)
                        .FirstOrDefaultAsync(r => r.RFQId == dto.RFQId.Value);

                    if (rfq == null)
                        throw new InvalidOperationException("Invalid RFQ.");

                    if (rfq.IsActive == EStatus1.Complete)
                        throw new InvalidOperationException("RFQ already closed.");

                    // HARD OVERRIDE (security)
                    dto.VendorId = rfq.VendorId;
                    dto.Total = rfq.Total;
                }


                var header = new tblPurchaseOrderHeader
                {
                    VendorId = dto.VendorId,
                    RFQId = dto.RFQId,
                    ConfirmationDate = dto.ConfirmationDate,
                    Discount = dto.Discount,
                    Tax = dto.Tax,
                    Total = dto.LineItems.Sum(x => x.Quantity * x.UnitPrice),
                    TermsAndCondition = dto.TermsAndCondition,
                    CreatedDate = DateTime.Now,
                    CreatedBy = "Admin",
                    IsActive = EStatus1.Posted // CONFIRMED PO

                };

                await _context.PurchaseOrderHeader.AddAsync(header);
                await _context.SaveChangesAsync(); // POId generated here

                foreach (var li in dto.LineItems)
                {
                    var detail = new tblPurchaseOrderItem
                    {
                        POId = header.POId,
                        ProductId = li.ProductId,
                        Quantity = li.Quantity,
                        UnitPrice = li.UnitPrice,
                        Amount = li.Quantity * li.UnitPrice
                    };

                    await _context.PurchaseOrderItem.AddAsync(detail);
                }

                await _context.SaveChangesAsync();

                header.ReferenceNo = $"PO-{header.POId.ToString().PadLeft(5, '0')}";
                _context.PurchaseOrderHeader.Update(header);


                if (dto.RFQId.HasValue)
                {
                    var rfq = await _context.RequestForQuotationHeader
                        .FirstOrDefaultAsync(r => r.RFQId == dto.RFQId.Value);

                    if (rfq.IsActive == EStatus1.PurchaseOrder)
                        throw new InvalidOperationException("PO already created for this RFQ.");


                    if (rfq != null)
                    {
                        rfq.IsActive = EStatus1.PurchaseOrder;
                        _context.RequestForQuotationHeader.Update(rfq);
                    }
                }

                // ✅ Increment Vendor Purchases
                var vendor = await _context.VendorMaster
                    .FirstOrDefaultAsync(v => v.VendorId == dto.VendorId);

                if (vendor != null)
                {
                    vendor.Purchases = (vendor.Purchases ?? 0) + 1;
                    _context.VendorMaster.Update(vendor);
                }

                await _context.SaveChangesAsync();

                dto.POId = header.POId;

                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(
                    $"AddPurchaseOrderAsync Error: {ex.Message}"
                );
                return false;
            }
        }



        public async Task<(bool Success, string Message)> UpdatePurchaseOrderAsync(int id, PurchaseOrderHeaderDTO dto)
        {
            try
            {
                var header = await _context.PurchaseOrderHeader
                    .FirstOrDefaultAsync(x => x.POId == id);

                if (header == null)
                    return (false, "PO record not found.");

                if (header.IsActive != EStatus1.Posted)
                    return (false, "This PO is already Posted and cannot be edited.");

                if (dto.LineItems.Any(li => li.Quantity < 0 || li.UnitPrice < 0))
                    return (false, "Quantity and Unit Price cannot be negative.");

                header.VendorId = dto.VendorId;
                header.RFQId = dto.RFQId;
                header.ConfirmationDate = dto.ConfirmationDate;
                header.Discount = dto.Discount;
                header.Tax = dto.Tax;
                header.Total = dto.LineItems.Sum(x => x.Quantity * x.UnitPrice);
                header.TermsAndCondition = dto.TermsAndCondition;
                //header.IsActive = dto.IsActive;
                header.UpdatedDate = DateTime.Now;
                header.UpdatedBy = "System";

                foreach (var li in dto.LineItems)
                {
                    var existing = await _context.PurchaseOrderItem
                        .FirstOrDefaultAsync(x => x.POId == id && x.ProductId == li.ProductId);

                    decimal lineAmount = li.Quantity * li.UnitPrice;

                    if (existing != null)
                    {
                        existing.Quantity = li.Quantity;
                        existing.UnitPrice = li.UnitPrice;
                        existing.Amount = lineAmount;
                    }
                    else
                    {
                        var newLine = new tblPurchaseOrderItem
                        {
                            POId = id,
                            ProductId = li.ProductId,
                            Quantity = li.Quantity,
                            UnitPrice = li.UnitPrice,
                            Amount = lineAmount
                        };

                        await _context.PurchaseOrderItem.AddAsync(newLine);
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
                var header = await _context.PurchaseOrderHeader.FindAsync(id);
                if (header == null) return false;

                header.IsActive = isActive ? EStatus1.Active : EStatus1.Inactive;
                header.UpdatedDate = DateTime.Now;
                header.UpdatedBy = "System";

                _context.PurchaseOrderHeader.Update(header);
                await _context.SaveChangesAsync();

                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> SetStatusAsync(int poId, EStatus1 status)
        {
            var po = await _context.PurchaseOrderHeader.FindAsync(poId);
            if (po == null) return false;

            po.IsActive = status;
            po.UpdatedDate = DateTime.Now;
            po.UpdatedBy = "System";

            _context.PurchaseOrderHeader.Update(po);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<List<PurchaseOrderHeaderDTO>> GetPostedPurchaseOrdersAsync()
        {
            return await _context.PurchaseOrderHeader
                .Where(x => x.IsActive == EStatus1.Posted)
                .Select(x => new PurchaseOrderHeaderDTO
                {
                    POId = x.POId,
                    ReferenceNo = x.ReferenceNo, // 🔥 REQUIRED
                    VendorId = x.VendorId,
                    ConfirmationDate = x.ConfirmationDate
                })
                .ToListAsync();
        }


    }
}
