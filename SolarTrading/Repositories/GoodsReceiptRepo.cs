using Microsoft.EntityFrameworkCore;
using SolarTrading.DTOs;
using SolarTrading.Helpers;
using SolarTrading.Interfaces;
using SolarTrading.Models;

namespace SolarTrading.Repositories
{
    public class GoodsReceiptRepo : IGoodsReceiptRepo
    {
        private readonly STSDbContext _context;

        public GoodsReceiptRepo(STSDbContext context)
        {
            _context = context;
        }

        public async Task<List<tblGoodsReceiptHeader>> GetAllGoodsReceiptAsync()
        {
            return await _context.GoodsReceiptHeader
                .Include(x => x.Vendor)      // 🔥 Vendor load karega
                .Include(x => x.PurchaseOrderHeader)      // 🔥 PurchaseOrderHeader load karega
                .Include(x => x.Warehouse)      // 🔥 Warehouse load karega
                .OrderByDescending(x => x.GRId)
                .ToListAsync();
        }


        public async Task<GoodsReceiptHeaderDTO> GetGoodsReceiptByIdAsync(int id)
        {
            var header = await _context.GoodsReceiptHeader
                .FirstOrDefaultAsync(x => x.GRId == id);

            if (header == null) return null;

            var dto = new GoodsReceiptHeaderDTO
            {
                GRPOId = header.GRId,
                ReferenceNo = header.ReferenceNo,
                VendorId = header.VendorId,
                POId = header.POId,
                WarehouseId = header.WarehouseId,
                OperationType = header.OperationType,
                ScheduledDate = header.ScheduledDate,
                DeadlineDate = header.DeadlineDate,
                IsActive = header.IsActive,

                LineItems = await _context.GoodsReceiptItem
                    .Where(li => li.GRId == id)
                    .Select(li => new GoodsReceiptItemLineItemsDTO
                    {
                        GRPOId = li.GRId,
                        ProductId = li.ProductId,
                        Quantity = li.Quantity
                    }).ToListAsync()
            };

            return dto;
        }


        public async Task<bool> AddGoodsReceiptAsync(GoodsReceiptHeaderDTO dto)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                // 1️⃣ Validate PO FIRST
                if (!dto.POId.HasValue)
                    throw new InvalidOperationException("Purchase Order is required.");

                var po = await _context.PurchaseOrderHeader
                    .FirstOrDefaultAsync(x => x.POId == dto.POId.Value);

                if (po == null)
                    throw new InvalidOperationException("Purchase Order not found.");

                if (po.IsActive != EStatus1.Posted)
                    throw new InvalidOperationException(
                        $"This Purchase Order is already processed. Current status: {po.IsActive}"
                    );

                // 2️⃣ Create GR Header
                var header = new tblGoodsReceiptHeader
                {
                    VendorId = dto.VendorId,
                    POId = dto.POId,
                    WarehouseId = dto.WarehouseId,
                    OperationType = dto.OperationType,
                    ScheduledDate = dto.ScheduledDate,
                    DeadlineDate = dto.DeadlineDate,
                    CreatedDate = DateTime.Now,
                    CreatedBy = "Admin",
                    IsActive = EStatus1.Done
                };

                await _context.GoodsReceiptHeader.AddAsync(header);
                await _context.SaveChangesAsync();

                // 3️⃣ Line Items + Inventory
                foreach (var li in dto.LineItems)
                {
                    await _context.GoodsReceiptItem.AddAsync(new tblGoodsReceiptItem
                    {
                        GRId = header.GRId,
                        ProductId = li.ProductId,
                        Quantity = li.Quantity
                    });

                    var inventory = await _context.Inventory
                        .FirstOrDefaultAsync(i =>
                            i.WarehouseId == dto.WarehouseId &&
                            i.ProductId == li.ProductId);

                    if (inventory != null)
                    {
                        inventory.Quantity += li.Quantity;
                        _context.Inventory.Update(inventory);
                    }
                    else
                    {
                        await _context.Inventory.AddAsync(new tblInventory
                        {
                            WarehouseId = dto.WarehouseId,
                            ProductId = li.ProductId,
                            Quantity = li.Quantity
                        });
                    }

                    var product = await _context.ProductMaster
                        .FirstOrDefaultAsync(p => p.ProductId == li.ProductId);

                    if (product != null)
                    {
                        product.In += (int)li.Quantity;
                        product.QuantityOnHand += (int)li.Quantity;
                        _context.ProductMaster.Update(product);
                    }
                }

                // 4️⃣ Reference No
                header.ReferenceNo = $"GR-{header.GRId.ToString().PadLeft(5, '0')}";
                _context.GoodsReceiptHeader.Update(header);

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return true;
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                System.Diagnostics.Debug.WriteLine($"AddGoodsReceiptAsync Error: {ex.Message}");
                throw; // 🔥 THIS IS THE KEY
            }
        }




        public async Task<(bool Success, string Message)> UpdateGoodsReceiptAsync(int id, GoodsReceiptHeaderDTO dto)
        {
            try
            {
                var header = await _context.GoodsReceiptHeader
                    .FirstOrDefaultAsync(x => x.GRId == id);

                if (header == null)
                    return (false, "GR record not found.");

                if (header.IsActive == EStatus1.Done)
                    return (false, "This GR is already COMPLETE and cannot be edited.");

                header.VendorId = dto.VendorId;
                header.POId = dto.POId;
                header.WarehouseId = dto.WarehouseId;
                header.OperationType = dto.OperationType;
                header.ScheduledDate = dto.ScheduledDate;
                header.DeadlineDate = dto.DeadlineDate;
                //header.IsActive = dto.IsActive;
                header.UpdatedDate = DateTime.Now;
                header.UpdatedBy = "Admin";

                // Update or Add Line Items
                foreach (var li in dto.LineItems)
                {
                    var existing = await _context.GoodsReceiptItem
                        .FirstOrDefaultAsync(x => x.GRId == id && x.ProductId == li.ProductId);

                    if (existing != null)
                    {
                        existing.Quantity = li.Quantity;
                    }
                    else
                    {
                        var newLine = new tblGoodsReceiptItem
                        {
                            GRId = id,
                            ProductId = li.ProductId,
                            Quantity = li.Quantity
                        };

                        await _context.GoodsReceiptItem.AddAsync(newLine);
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
                var header = await _context.GoodsReceiptHeader.FindAsync(id);
                if (header == null) return false;

                header.IsActive = isActive ? EStatus1.Active : EStatus1.Inactive;
                header.UpdatedDate = DateTime.Now;
                header.UpdatedBy = "System";

                _context.GoodsReceiptHeader.Update(header);
                await _context.SaveChangesAsync();

                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> SetStatusAsync(int grId, EStatus1 status)
        {
            var gr = await _context.GoodsReceiptHeader.FindAsync(grId);
            if (gr == null) return false;

            gr.IsActive = status;
            gr.UpdatedDate = DateTime.Now;
            gr.UpdatedBy = "System";

            _context.GoodsReceiptHeader.Update(gr);
            await _context.SaveChangesAsync();
            return true;
        }


    }
}
