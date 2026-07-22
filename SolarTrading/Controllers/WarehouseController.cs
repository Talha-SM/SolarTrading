using Microsoft.AspNetCore.Mvc;
using SolarTrading.Interfaces;
using SolarTrading.Models;
using SolarTrading.Helpers;

namespace SolarTrading.Controllers
{
    public class WarehouseController : Controller
    {
        private readonly IWarehouseRepo _warehouseRepo;

        public WarehouseController(IWarehouseRepo warehouseRepo)
        {
            _warehouseRepo = warehouseRepo;
        }

        public async Task<IActionResult> Index()
        {
            var data = await _warehouseRepo.GetAllWarehousesAsync();
            return View(data);
        }

        public async Task<IActionResult> InventoryReport()
        {
            var reportData = await _warehouseRepo.GetInventoryReportAsync();
            return View(reportData);
        }

        public async Task<IActionResult> ValuationReport()
        {
            var reportData = await _warehouseRepo.GetValuationReportAsync();
            return View(reportData);
        }

    }
}
