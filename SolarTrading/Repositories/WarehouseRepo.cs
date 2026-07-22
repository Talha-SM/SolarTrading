using Microsoft.EntityFrameworkCore;
using SolarTrading.DTOs;
using SolarTrading.Interfaces;
using SolarTrading.Models;

public class WarehouseRepo : IWarehouseRepo
{
    private readonly STSDbContext _db;

    public WarehouseRepo(STSDbContext db)
    {
        _db = db;
    }

    public async Task<List<tblWarehouseMaster>> GetAllWarehousesAsync()
    {
        return await _db.WarehouseMaster
            .OrderByDescending(x => x.WarehouseId)
            .ToListAsync();
    }

    public async Task<List<InventoryReportDTO>> GetInventoryReportAsync()
    {
        var report = await _db.GoodsReceiptHeader
            .Include(gr => gr.GoodsReceiptItem)
            .ThenInclude(item => item.ProductMaster)
            .Include(gr => gr.Warehouse)
            .SelectMany(gr => gr.GoodsReceiptItem.Select(item => new InventoryReportDTO
            {
                ProductName = item.ProductMaster.ProductName,
                WarehouseName = gr.Warehouse.WarehouseName,
                UOM = item.ProductMaster.UOM,
                QtyIn = item.Quantity,
                QtyOut = _db.DeliveryNoteItem
                            .Where(dn => dn.ProductId == item.ProductId && dn.DeliveryNoteHeader.WarehouseId == gr.WarehouseId)
                            .Sum(dn => (decimal?)dn.Quantity) ?? 0,
                Available = item.Quantity - (_db.DeliveryNoteItem
                            .Where(dn => dn.ProductId == item.ProductId && dn.DeliveryNoteHeader.WarehouseId == gr.WarehouseId)
                            .Sum(dn => (decimal?)dn.Quantity) ?? 0)
            }))
            .ToListAsync();

        return report;
    }

    public async Task<List<ValuationReportDTO>> GetValuationReportAsync()
    {
        // 1️⃣ Load all GRs with items and warehouse
        var grHeaders = await _db.GoodsReceiptHeader
            .Include(gr => gr.GoodsReceiptItem)
                .ThenInclude(item => item.ProductMaster)
            .Include(gr => gr.Warehouse)
            .OrderBy(gr => gr.GRId)
            .ToListAsync();

        // 2️⃣ Load all LandedCostHeaders with items
        var landedCostHeaders = await _db.LandedCostHeader
            .Include(lc => lc.LandedCostItem)
            .ToListAsync();

        var report = new List<ValuationReportDTO>();

        foreach (var gr in grHeaders)
        {
            // ----------------------
            // 3️⃣ Normal GR Line Items
            // ----------------------
            foreach (var item in gr.GoodsReceiptItem)
            {
                var product = item.ProductMaster;

                report.Add(new ValuationReportDTO
                {
                    GRId = gr.GRId,
                    ReferenceNo = gr.ReferenceNo,
                    ProductName = product.ProductName,
                    WarehouseName = gr.Warehouse.WarehouseName,
                    Qty = item.Quantity,
                    UOM = product.UOM,
                    UnitPrice = product.CostPrice ?? 0,
                    Total = item.Quantity * (product.CostPrice ?? 0),
                    IsLandedCost = false
                });
            }

            // ----------------------
            // 4️⃣ Landed Cost Rows
            // ----------------------
            var relatedLCHeaders = landedCostHeaders
                .Where(lcHeader => lcHeader.GRId == gr.GRId)
                .ToList();

            foreach (var lcHeader in relatedLCHeaders)
            {
                foreach (var lcItem in lcHeader.LandedCostItem)
                {
                    var product = await _db.ProductMaster
                        .FirstOrDefaultAsync(p => p.ProductId == lcItem.ProductId);

                    report.Add(new ValuationReportDTO
                    {
                        GRId = gr.GRId,
                        ProductName = product?.ProductName ?? "Unknown Product",
                        WarehouseName = gr.Warehouse.WarehouseName,
                        Qty = 0,
                        UOM = "-",
                        UnitPrice = null,
                        Total = lcItem.Cost, // ✅ Total comes from LandedCostItem
                        IsLandedCost = true
                    });
                }
            }
        }

        return report;
    }



}



