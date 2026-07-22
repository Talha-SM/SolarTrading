using Microsoft.EntityFrameworkCore;
using SolarTrading.DTOs;
using SolarTrading.Helpers;
using SolarTrading.Interfaces;
using SolarTrading.Models;

namespace SolarTrading.Repositories
{
    public class VendorBillRepo : IVendorBillRepo
    {
        private readonly STSDbContext _context;

        public VendorBillRepo(STSDbContext context)
        {
            _context = context;
        }


        public async Task<List<tblVendorBillHeader>> GetAllVendorBillsAsync()
        {
            return await _context.VendorBillHeader
                .Include(x => x.VendorMaster)
                .Include(X => X.PurchaseOrderHeader)
                .Include(x => x.VendorBillItem)
                .OrderByDescending(x => x.BillId)
                .ToListAsync();
        }


        public async Task<VendorBillHeaderDTO> GetVendorBillByIdAsync(int id)
        {
            var header = await _context.VendorBillHeader
                .FirstOrDefaultAsync(x => x.BillId == id);

            if (header == null) return null;

            var dto = new VendorBillHeaderDTO
            {
                BillId = header.BillId,
                ReferenceNo = header.ReferenceNo,
                BillDate = header.BillDate,
                VendorId = header.VendorId,
                POId = header.POId,
                GRId = header.GRId,
                Total = header.Total,
                IsActive = header.IsActive,

                LineItems = await _context.VendorBillItem
                    .Where(x => x.BillId == header.BillId)
                    .Join(_context.ProductMaster,
                          bi => bi.ProductId,
                          p => p.ProductId,
                          (bi, p) => new VendorBillItemDTO
                          {
                              ProductId = bi.ProductId,
                              //ProductName = p.ProductName,
                              Quantity = bi.Quantity,
                              UnitPrice = bi.UnitPrice,
                              Amount = bi.Amount
                          })
                    .ToListAsync()
            };

            //// 🔥 ADD VENDOR NAME HERE (EXACT PLACE)
            //dto.VendorName = await _context.VendorMaster
            //    .Where(v => v.VendorId == header.VendorId)
            //    .Select(v => v.VendorName)
            //    .FirstOrDefaultAsync() ?? "";

            return dto;
        }

        public async Task<bool> AddVendorBillAsync(VendorBillHeaderDTO dto)
        {
            try
            {
                if (dto.LineItems.Any(li => li.Quantity < 1 || li.UnitPrice < 1))
                {
                    throw new InvalidOperationException("Quantity and Unit Price cannot be negative.");
                }

                var header = new tblVendorBillHeader
                {
                    BillDate = dto.BillDate,
                    VendorId = dto.VendorId,
                    POId = dto.POId,
                    GRId = dto.GRId,
                    Total = dto.LineItems.Sum(x => x.Quantity * x.UnitPrice),
                    IsActive = EStatus1.UnPaid,
                    CreatedBy = "Admin"
                };

                await _context.VendorBillHeader.AddAsync(header);
                await _context.SaveChangesAsync();

                // ADD ITEMS
                foreach (var li in dto.LineItems)
                {
                    var detail = new tblVendorBillItem
                    {
                        BillId = header.BillId,
                        ProductId = li.ProductId,
                        Quantity = li.Quantity,
                        UnitPrice = li.UnitPrice,
                        Amount = li.Quantity * li.UnitPrice
                    };

                    await _context.VendorBillItem.AddAsync(detail);
                }

                await _context.SaveChangesAsync();

                // UPDATE REFERENCE NO
                header.ReferenceNo = $"BILL-{header.BillId.ToString().PadLeft(5, '0')}";
                _context.VendorBillHeader.Update(header);

                // ✅ Increment Vendor Invoices counter
                var vendor = await _context.VendorMaster
                    .FirstOrDefaultAsync(v => v.VendorId == dto.VendorId);

                if (vendor != null)
                {
                    vendor.Invoices = (vendor.Invoices ?? 0) + 1;
                    _context.VendorMaster.Update(vendor);
                }

                await _context.SaveChangesAsync();

                dto.BillId = header.BillId;
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<(bool Success, string Message)> UpdateVendorBillAsync(int id, VendorBillHeaderDTO dto)
        {
            try
            {
                var header = await _context.VendorBillHeader.FindAsync(id);
                if (header == null)
                    return (false, "PO record not found.");

                if (header.IsActive == EStatus1.Posted)
                    return (false, "This PO is already COMPLETE and cannot be edited.");

                if (dto.LineItems.Any(li => li.Quantity < 0 || li.UnitPrice < 0))
                    return (false, "Quantity and Unit Price cannot be negative.");

                header.BillDate = dto.BillDate;
                header.VendorId = dto.VendorId;
                header.POId = dto.POId;
                header.GRId = dto.GRId;
                header.Total = dto.LineItems.Sum(x => x.Quantity * x.UnitPrice);
                //header.IsActive = dto.IsActive;
                header.UpdatedDate = DateTime.Now;
                header.UpdatedBy = "System";

                // Update or Add Items
                foreach (var li in dto.LineItems)
                {
                    var existing = await _context.VendorBillItem
                        .FirstOrDefaultAsync(x => x.BillId == id && x.ProductId == li.ProductId);

                    decimal lineAmount = li.Quantity * li.UnitPrice;

                    if (existing != null)
                    {
                        existing.Quantity = li.Quantity;
                        existing.UnitPrice = li.UnitPrice;
                        existing.Amount = lineAmount;
                    }
                    else
                    {
                        await _context.VendorBillItem.AddAsync(new tblVendorBillItem
                        {
                            BillId = id,
                            ProductId = li.ProductId,
                            Quantity = li.Quantity,
                            UnitPrice = li.UnitPrice,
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

        // -----------------------------------------------------
        // TOGGLE STATUS
        // -----------------------------------------------------
        public async Task<bool> ToggleStatusAsync(int id, int isActive)
        {
            var header = await _context.VendorBillHeader.FindAsync(id);
            if (header == null) return false;

            header.IsActive = (EStatus1)isActive;
            header.UpdatedDate = DateTime.Now;

            _context.VendorBillHeader.Update(header);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> SetStatusAsync(int billId, EStatus1 status)
        {
            var bill = await _context.VendorBillHeader.FindAsync(billId);
            if (bill == null) return false;

            bill.IsActive = status;
            bill.UpdatedDate = DateTime.Now;
            bill.UpdatedBy = "System";

            _context.VendorBillHeader.Update(bill);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
