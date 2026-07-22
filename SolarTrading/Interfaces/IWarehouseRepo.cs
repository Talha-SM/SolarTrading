using SolarTrading.Models;
using SolarTrading.DTOs;

namespace SolarTrading.Interfaces
{
    public interface IWarehouseRepo
    {
        Task<List<tblWarehouseMaster>> GetAllWarehousesAsync();
        Task<List<InventoryReportDTO>> GetInventoryReportAsync();
        Task<List<ValuationReportDTO>> GetValuationReportAsync();

    }
}
