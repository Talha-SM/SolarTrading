using SolarTrading.DTOs;
using SolarTrading.Models;

namespace SolarTrading.Interfaces
{
    public interface IProductRepo
    {
        Task<List<tblProductMaster>> GetAllProductsAsync();
        Task<ProductMasterDTO> GetProductByIdAsync(int id);
        Task<bool> AddProductAsync(ProductMasterDTO dto);
        Task<bool> UpdateProductAsync(int id, ProductMasterDTO dto);
        Task<bool> ToggleStatusAsync(int id, bool isActive);
        Task<bool> DeleteProductAsync(int id);
    }
}
