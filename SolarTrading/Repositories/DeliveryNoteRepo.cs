using Microsoft.EntityFrameworkCore;
using SolarTrading.DTOs;
using SolarTrading.Helpers;
using SolarTrading.Interfaces;
using SolarTrading.Models;

namespace SolarTrading.Repositories
{
    public class DeliveryNoteRepo : IDeliveryNoteRepo
    {
        private readonly STSDbContext _context;

        public DeliveryNoteRepo(STSDbContext context)
        {
            _context = context;
        }

        public async Task<List<tblDeliveryNoteHeader>> GetAllDeliveryNoteAsync()
        {
            return await _context.DeliveryNoteHeader
                .Include(x => x.CustomerMaster)      
                .Include(x => x.SalesOrderHeader)      
                .Include(x => x.Warehouse)      
                .OrderByDescending(x => x.DNId)
                .ToListAsync();
        }


        public async Task<DeliveryNoteHeaderDTO> GetDeliveryNoteByIdAsync(int id)
        {
            var header = await _context.DeliveryNoteHeader
                .FirstOrDefaultAsync(x => x.DNId == id);

            if (header == null) return null;

            var dto = new DeliveryNoteHeaderDTO
            {
                DNId = header.DNId,
                ReferenceNo = header.ReferenceNo,
                CustomerId = header.CustomerId,
                SOId = header.SOId,
                WarehouseId = header.WarehouseId,
                OperationType = header.OperationType,
                ScheduledDate = header.ScheduledDate,
                IsActive = header.IsActive,

                LineItems = await _context.DeliveryNoteItem
                    .Where(li => li.DNId == id)
                    .Select(li => new DeliveryNoteItemLineItemsDTO
                    {
                        DNId = li.DNId,
                        ProductId = li.ProductId,
                        Quantity = li.Quantity
                    }).ToListAsync()
            };

            return dto;
        }


        public async Task<bool> AddDeliveryNoteAsync(DeliveryNoteHeaderDTO dto)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                // 1️⃣ Validate SO
                if (!dto.SOId.HasValue)
                    throw new InvalidOperationException("Sales Order is required.");

                var so = await _context.SalesOrderHeader
                    .FirstOrDefaultAsync(x => x.SOId == dto.SOId.Value);

                if (so == null)
                    throw new InvalidOperationException("Sales Order not found.");

                if (so.IsActive != EStatus1.Posted)
                    throw new InvalidOperationException(
                        $"This Sales Order is already processed. Current status: {so.IsActive}"
                    );

                // 2️⃣ Create Delivery Note Header
                var header = new tblDeliveryNoteHeader
                {
                    CustomerId = dto.CustomerId,
                    SOId = dto.SOId,
                    WarehouseId = dto.WarehouseId,
                    OperationType = dto.OperationType,
                    ScheduledDate = dto.ScheduledDate,
                    CreatedDate = DateTime.Now,
                    CreatedBy = "Admin",
                    IsActive = EStatus1.Done
                };

                await _context.DeliveryNoteHeader.AddAsync(header);
                await _context.SaveChangesAsync();

                // 3️⃣ Process Line Items
                foreach (var li in dto.LineItems)
                {
                    // 🔴 Check Inventory Availability
                    var inventory = await _context.Inventory
                        .FirstOrDefaultAsync(i =>
                            i.WarehouseId == dto.WarehouseId &&
                            i.ProductId == li.ProductId);

                    if (inventory == null)
                    {
                        throw new InvalidOperationException(
                            $"Product ID {li.ProductId} is not available in this warehouse."
                        );
                    }

                    if (inventory.Quantity < li.Quantity)
                    {
                        throw new InvalidOperationException(
                            $"Insufficient stock for Product ID {li.ProductId}. " +
                            $"Available: {inventory.Quantity}, Required: {li.Quantity}"
                        );
                    }

                    // 4️⃣ Insert Delivery Note Item
                    var detail = new tblDeliveryNoteItem
                    {
                        DNId = header.DNId,
                        ProductId = li.ProductId,
                        Quantity = li.Quantity
                    };

                    await _context.DeliveryNoteItem.AddAsync(detail);

                    // 5️⃣ Update Inventory (MINUS)
                    inventory.Quantity -= li.Quantity;
                    _context.Inventory.Update(inventory);

                    // 6️⃣ Update Product Master (OUT + , QOH -)
                    var product = await _context.ProductMaster
                        .FirstOrDefaultAsync(p => p.ProductId == li.ProductId);

                    if (product != null)
                    {
                        product.Out += (int)li.Quantity;
                        product.QuantityOnHand -= (int)li.Quantity;
                        _context.ProductMaster.Update(product);
                    }
                }

                // 7️⃣ Generate Reference No
                header.ReferenceNo = $"DN-{header.DNId.ToString().PadLeft(5, '0')}";
                _context.DeliveryNoteHeader.Update(header);

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return true;
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                System.Diagnostics.Debug.WriteLine($"AddDeliveryNoteAsync Error: {ex.Message}");
                throw; // 🔥 Important so controller shows exact message
            }
        }


        public async Task<(bool Success, string Message)> UpdateDeliveryNoteAsync(int id, DeliveryNoteHeaderDTO dto)
        {
            try
            {
                var header = await _context.DeliveryNoteHeader
                    .FirstOrDefaultAsync(x => x.DNId == id);

                if (header == null)
                    return (false, "DN record not found.");

                if (header.IsActive == EStatus1.Done)
                    return (false, "This DN is already COMPLETE and cannot be edited.");

                header.CustomerId = dto.CustomerId;
                header.SOId = dto.SOId;
                header.WarehouseId = dto.WarehouseId;
                header.OperationType = dto.OperationType;
                header.ScheduledDate = dto.ScheduledDate;
                //header.IsActive = dto.IsActive;
                header.UpdatedDate = DateTime.Now;
                header.UpdatedBy = "Admin";

                // Update or Add Line Items
                foreach (var li in dto.LineItems)
                {
                    var existing = await _context.DeliveryNoteItem
                        .FirstOrDefaultAsync(x => x.DNId == id && x.ProductId == li.ProductId);

                    if (existing != null)
                    {
                        existing.Quantity = li.Quantity;
                    }
                    else
                    {
                        var newLine = new tblDeliveryNoteItem
                        {
                            DNId = id,
                            ProductId = li.ProductId,
                            Quantity = li.Quantity
                        };

                        await _context.DeliveryNoteItem.AddAsync(newLine);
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

        // ---------------------------------------------------------
        // TOGGLE ACTIVE/INACTIVE
        // ---------------------------------------------------------
        public async Task<bool> ToggleStatusAsync(int id, bool isActive)
        {
            try
            {
                var header = await _context.DeliveryNoteHeader.FindAsync(id);
                if (header == null) return false;

                header.IsActive = isActive ? EStatus1.Active : EStatus1.Inactive;
                header.UpdatedDate = DateTime.Now;
                header.UpdatedBy = "System";

                _context.DeliveryNoteHeader.Update(header);
                await _context.SaveChangesAsync();

                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> SetStatusAsync(int dnId, EStatus1 status)
        {
            var dn = await _context.DeliveryNoteHeader.FindAsync(dnId);
            if (dn == null) return false;

            dn.IsActive = status;
            dn.UpdatedDate = DateTime.Now;
            dn.UpdatedBy = "System";

            _context.DeliveryNoteHeader.Update(dn);
            await _context.SaveChangesAsync();
            return true;
        }

    }
}
