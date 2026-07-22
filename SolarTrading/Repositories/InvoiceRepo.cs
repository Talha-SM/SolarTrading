using Microsoft.EntityFrameworkCore;
using SolarTrading.DTOs;
using SolarTrading.Helpers;
using SolarTrading.Interfaces;
using SolarTrading.Models;

namespace SolarTrading.Repositories
{
    public class InvoiceRepo : IInvoiceRepo
    {
        private readonly STSDbContext _context;

        public InvoiceRepo(STSDbContext context)
        {
            _context = context;
        }


        public async Task<List<tblInvoiceHeader>> GetAllInvoicesAsync()
        {
            return await _context.InvoiceHeader
                .Include(x => x.CustomerMaster)
                .Include(X => X.SalesOrderHeader)
                .Include(x => x.InvoiceItem)
                .OrderByDescending(x => x.InvId)
                .ToListAsync();
        }


        public async Task<InvoiceDTO> GetInvoiceByIdAsync(int id)
        {
            var header = await _context.InvoiceHeader
                .FirstOrDefaultAsync(x => x.InvId == id);

            if (header == null) return null;

            var dto = new InvoiceDTO
            {
                InvId = header.InvId,
                ReferenceNo = header.ReferenceNo,
                InvoiceDate = header.InvoiceDate,
                DeliveryDate = header.DeliveryDate,
                CustomerId = header.CustomerId,
                SOId = header.SOId,
                Total = header.Total,
                IsActive = header.IsActive,

                LineItems = await _context.InvoiceItem
                    .Where(x => x.InvId == id)
                    .Select(li => new InvoiceItemDTO
                    {
                        ProductId = li.ProductId,
                        Quantity = li.Quantity,
                        UnitPrice = li.UnitPrice,
                        Amount = li.Amount
                    }).ToListAsync()
            };

            return dto;
        }


        public async Task<bool> AddInvoiceAsync(InvoiceDTO dto)
        {
            try
            {
                if (dto.LineItems.Any(li => li.Quantity < 1 || li.UnitPrice < 1))
                {
                    throw new InvalidOperationException("Quantity and Unit Price cannot be negative.");
                }

                var header = new tblInvoiceHeader
                {
                    InvoiceDate = dto.InvoiceDate,
                    DeliveryDate = dto.DeliveryDate,
                    CustomerId = dto.CustomerId,
                    SOId = dto.SOId,
                    Total = dto.LineItems.Sum(x => x.Quantity * x.UnitPrice),
                    IsActive = EStatus1.UnPaid,
                    CreatedBy = "Admin"
                };

                await _context.InvoiceHeader.AddAsync(header);
                await _context.SaveChangesAsync();

                // ADD ITEMS
                foreach (var li in dto.LineItems)
                {
                    var detail = new tblInvoiceItem
                    {
                        InvId = header.InvId,
                        ProductId = li.ProductId,
                        Quantity = li.Quantity,
                        UnitPrice = li.UnitPrice,
                        Amount = li.Quantity * li.UnitPrice
                    };

                    await _context.InvoiceItem.AddAsync(detail);
                }

                await _context.SaveChangesAsync();

                // UPDATE REFERENCE NO
                header.ReferenceNo = $"INV-{header.InvId.ToString().PadLeft(5, '0')}";
                _context.InvoiceHeader.Update(header);

                // ✅ Increment Customer Invoices counter
                var customer = await _context.CustomerMaster
                    .FirstOrDefaultAsync(v => v.CustomerId == dto.CustomerId);

                if (customer != null)
                {
                    customer.Invoices = (customer.Invoices ?? 0) + 1;
                    _context.CustomerMaster.Update(customer);
                }

                await _context.SaveChangesAsync();

                dto.InvId = header.InvId;
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<(bool Success, string Message)> UpdateInvoiceAsync(int id, InvoiceDTO dto)
        {
            try
            {
                var header = await _context.InvoiceHeader.FindAsync(id);
                if (header == null)
                    return (false, "PO record not found.");

                if (header.IsActive == EStatus1.Posted)
                    return (false, "This PO is already COMPLETE and cannot be edited.");

                if (dto.LineItems.Any(li => li.Quantity < 0 || li.UnitPrice < 0))
                    return (false, "Quantity and Unit Price cannot be negative.");

                header.InvoiceDate = dto.InvoiceDate;
                header.DeliveryDate = dto.DeliveryDate;
                header.CustomerId = dto.CustomerId;
                header.SOId = dto.SOId;
                header.Total = dto.LineItems.Sum(x => x.Quantity * x.UnitPrice);
                //header.IsActive = dto.IsActive;
                header.UpdatedDate = DateTime.Now;
                header.UpdatedBy = "System";

                // Update or Add Items
                foreach (var li in dto.LineItems)
                {
                    var existing = await _context.InvoiceItem
                        .FirstOrDefaultAsync(x => x.InvId == id && x.ProductId == li.ProductId);

                    decimal lineAmount = li.Quantity * li.UnitPrice;

                    if (existing != null)
                    {
                        existing.Quantity = li.Quantity;
                        existing.UnitPrice = li.UnitPrice;
                        existing.Amount = lineAmount;
                    }
                    else
                    {
                        await _context.InvoiceItem.AddAsync(new tblInvoiceItem
                        {
                            InvId = id,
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
            var header = await _context.InvoiceHeader.FindAsync(id);
            if (header == null) return false;

            header.IsActive = (EStatus1)isActive;
            header.UpdatedDate = DateTime.Now;

            _context.InvoiceHeader.Update(header);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> SetStatusAsync(int invId, EStatus1 status)
        {
            var inv = await _context.InvoiceHeader.FindAsync(invId);
            if (inv == null) return false;

            inv.IsActive = status;
            inv.UpdatedDate = DateTime.Now;
            inv.UpdatedBy = "System";

            _context.InvoiceHeader.Update(inv);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
