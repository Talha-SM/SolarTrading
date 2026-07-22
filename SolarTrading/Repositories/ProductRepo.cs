using Microsoft.EntityFrameworkCore;
using SolarTrading.DTOs;
using SolarTrading.Helpers;
using SolarTrading.Interfaces;
using SolarTrading.Models;

namespace SolarTrading.Repositories
{
    public class ProductRepo : IProductRepo
    {
        private readonly STSDbContext _context;

        public ProductRepo(STSDbContext context)
        {
            _context = context;
        }

        public async Task<List<tblProductMaster>> GetAllProductsAsync()
        {
            return await _context.ProductMaster
                .OrderByDescending(x => x.ProductId)
                .ToListAsync();
        }

        public async Task<ProductMasterDTO> GetProductByIdAsync(int id)
        {
            var product = await _context.ProductMaster.FindAsync(id);
            if (product == null) return null;

            return new ProductMasterDTO
            {
                ProductId = product.ProductId,
                ProductCode = product.ProductCode,
                ProductName = product.ProductName,
                ProductDescription = product.ProductDescription,
                ProductCategory = product.ProductCategory,
                ProductType = product.ProductType,
                IsLandedCost = product.IsLandedCost,
                In = (int)product.In,
                Out = (int)product.Out,
                UOM = product.UOM,
                CostPrice = product.CostPrice,
                SalePrice = product.SalePrice,
                Currency = product.Currency,
                QuantityOnHand = (int)product.QuantityOnHand,
                ReorderLevel = product.ReorderLevel,
                CanBePurchased = product.CanBePurchased,
                CanBeSold = product.CanBeSold,
                IsActive = product.IsActive == EStatus1.Active
            };
        }

        public async Task<bool> AddProductAsync(ProductMasterDTO dto)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                // 1️⃣ Create product
                var entity = new tblProductMaster
                {
                    ProductName = dto.ProductName,
                    ProductDescription = dto.ProductDescription,
                    ProductCategory = dto.ProductCategory,
                    ProductType = dto.ProductType,
                    IsLandedCost = dto.IsLandedCost,
                    In = dto.In,
                    Out = dto.Out,
                    UOM = "PCs",  // Default
                    CostPrice = dto.CostPrice,
                    SalePrice = dto.SalePrice,
                    Currency = dto.Currency,
                    QuantityOnHand = dto.QuantityOnHand,
                    ReorderLevel = dto.ReorderLevel,
                    CanBePurchased = dto.CanBePurchased,
                    CanBeSold = dto.CanBeSold,
                    IsActive = dto.IsActive ? EStatus1.Active : EStatus1.Remove,
                    CreatedDate = DateTime.Now,
                    CreatedBy = "Admin"
                };

                await _context.ProductMaster.AddAsync(entity);
                await _context.SaveChangesAsync();

                // 2️⃣ Set ProductCode
                entity.ProductCode = $"PRO-{entity.ProductId.ToString().PadLeft(5, '0')}";
                _context.ProductMaster.Update(entity);
                await _context.SaveChangesAsync();

                // 3️⃣ Get all warehouses
                var warehouses = await _context.WarehouseMaster.ToListAsync();

                // 4️⃣ Initialize inventory for all warehouses
                foreach (var wh in warehouses)
                {
                    var inventory = new tblInventory
                    {
                        ProductId = entity.ProductId,
                        WarehouseId = wh.WarehouseId,
                        Quantity = 0
                    };
                    await _context.Inventory.AddAsync(inventory);
                }

                await _context.SaveChangesAsync();

                await transaction.CommitAsync();
                return true;
            }
            catch
            {
                await transaction.RollbackAsync();
                return false;
            }
        }


        public async Task<bool> UpdateProductAsync(int id, ProductMasterDTO dto)
        {
            try
            {
                var product = await _context.ProductMaster.FindAsync(id);
                if (product == null) return false;

                // Map DTO to entity
                product.ProductName = dto.ProductName;
                product.ProductDescription = dto.ProductDescription;
                product.ProductCategory = dto.ProductCategory;
                product.ProductType = dto.ProductType;
                product.IsLandedCost = dto.IsLandedCost;
                product.In = dto.In;
                product.Out = dto.Out;
                product.UOM = dto.UOM;
                product.CostPrice = dto.CostPrice;
                product.SalePrice = dto.SalePrice;
                product.Currency = dto.Currency;
                product.QuantityOnHand = dto.QuantityOnHand;
                product.ReorderLevel = dto.ReorderLevel;
                product.CanBePurchased = dto.CanBePurchased;
                product.CanBeSold = dto.CanBeSold;
                product.IsActive = dto.IsActive ? EStatus1.Active : EStatus1.Remove;
                product.UpdatedDate = DateTime.Now;
                product.UpdatedBy = "System";

                _context.ProductMaster.Update(product);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.Message);
                return false;
            }
        }


        public async Task<bool> ToggleStatusAsync(int id, bool isActive)
        {
            try
            {
                var product = await _context.ProductMaster.FindAsync(id);
                if (product == null) return false;

                product.IsActive = isActive ? EStatus1.Active : EStatus1.Remove;
                product.UpdatedDate = DateTime.Now;
                product.UpdatedBy = "System";

                _context.ProductMaster.Update(product);
                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }
        public async Task<bool> DeleteProductAsync(int id)
        {
            var product = await _context.ProductMaster.FindAsync(id);

            if (product == null)
                return false;

            product.IsActive = SolarTrading.Helpers.EStatus1.Remove;

            _context.ProductMaster.Update(product);
            await _context.SaveChangesAsync();

            return true;
        }
    }
}