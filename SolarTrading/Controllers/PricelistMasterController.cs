using Microsoft.AspNetCore.Mvc;
using SolarTrading.DTOs;
using SolarTrading.Helpers;
using SolarTrading.Interfaces;
using SolarTrading.Models;

namespace SolarTrading.Controllers
{
    public class PricelistMasterController : Controller
    {
        private readonly IPricelistRepo _pricelistRepo;
        private readonly IVendorRepo _vendorRepo;
        private readonly IProductRepo _productRepo;

        public PricelistMasterController(IPricelistRepo pricelistRepo, IVendorRepo vendorRepo, IProductRepo productRepo)
        {
            _pricelistRepo = pricelistRepo;
            _vendorRepo = vendorRepo;
            _productRepo = productRepo;
        }

        // ---------------------------------------------------------
        // INDEX - LIST ALL
        // ---------------------------------------------------------
        public async Task<IActionResult> Index()
        {
            var pricelists = await _pricelistRepo.GetAllPricelistsAsync();
            // This method should return List<tblPricelistMaster> with VendorMaster & ProductMaster loaded
            return View(pricelists);
        }

        // ---------------------------------------------------------
        // CREATE - GET
        // ---------------------------------------------------------
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await PopulateDropdownsAsync();
            return View(new PricelistMasterDTO());
        }

        // ---------------------------------------------------------
        // CREATE - POST
        // ---------------------------------------------------------
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(PricelistMasterDTO dto)
        {
            if (!ModelState.IsValid)
            {
                await PopulateDropdownsAsync();
                LogModelStateErrors();
                return View(dto);
            }

            var success = await _pricelistRepo.AddPricelistAsync(dto);
            if (!success)
            {
                await PopulateDropdownsAsync();
                ModelState.AddModelError("", "Failed to save pricelist record.");
                return View(dto);
            }

            return RedirectToAction(nameof(Index));
        }

        // ---------------------------------------------------------
        // EDIT - GET
        // ---------------------------------------------------------
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            await PopulateDropdownsAsync();
            var pricelist = await _pricelistRepo.GetPricelistByIdAsync(id);
            if (pricelist == null) return RedirectToAction(nameof(Index));
            return View(pricelist);
        }

        // ---------------------------------------------------------
        // EDIT - POST
        // ---------------------------------------------------------
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, PricelistMasterDTO dto)
        {
            if (!ModelState.IsValid)
            {
                await PopulateDropdownsAsync();
                LogModelStateErrors();
                return View(dto);
            }

            var updated = await _pricelistRepo.UpdatePricelistAsync(id, dto);
            if (!updated)
            {
                await PopulateDropdownsAsync();
                ModelState.AddModelError("", "Unable to update pricelist.");
                return View(dto);
            }

            return RedirectToAction(nameof(Index));
        }

        // ---------------------------------------------------------
        // DELETE - POST (form submit)
        // ---------------------------------------------------------
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _pricelistRepo.DeletePricelistAsync(id);
            if (!deleted)
            {
                TempData["Error"] = "Unable to delete pricelist.";
            }
            return RedirectToAction(nameof(Index));
        }

        // ---------------------------------------------------------
        // PRIVATE HELPERS
        // ---------------------------------------------------------
        private async Task PopulateDropdownsAsync()
        {
            // Only active vendors
            var allVendors = await _vendorRepo.GetAllVendorAsync() ?? new List<tblVendorMaster>();
            ViewBag.Vendors = allVendors.Where(v => v.IsActive == EStatus1.Active).ToList();

            // Only active products
            var allProducts = await _productRepo.GetAllProductsAsync() ?? new List<tblProductMaster>();
            ViewBag.Products = allProducts.Where(p => p.IsActive == EStatus1.Active).ToList();
        }

        private void LogModelStateErrors()
        {
            var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage);
            if (errors.Any())
            {
                System.Diagnostics.Debug.WriteLine("Validation Errors: " + string.Join(" | ", errors));
            }
        }
    }
}
