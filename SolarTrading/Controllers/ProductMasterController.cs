using Microsoft.AspNetCore.Mvc;
using SolarTrading.DTOs;
using SolarTrading.Interfaces;
using SolarTrading.Repositories;

namespace SolarTrading.Controllers
{
    public class ProductMasterController : Controller
    {
        private readonly IProductRepo _productRepo;

        public ProductMasterController(IProductRepo productRepo)
        {
            _productRepo = productRepo;
        }

        public async Task<IActionResult> Index()
        {
            var products = await _productRepo.GetAllProductsAsync();
            return View(products);
        }

        [HttpGet]
        public IActionResult Create() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ProductMasterDTO dto)
        {
            if (dto.ProductType == "Service")
            {
                dto.ProductCategory = "Service";
                dto.ReorderLevel = 0;
            }
            if (!ModelState.IsValid)
            {
                var errors = ModelState
                    .Where(x => x.Value.Errors.Count > 0)
                    .Select(x => $"{x.Key}: {string.Join(", ", x.Value.Errors.Select(e => e.ErrorMessage))}");
                System.Diagnostics.Debug.WriteLine("Validation errors:\n" + string.Join("\n", errors));
                return View(dto);
            }

            var success = await _productRepo.AddProductAsync(dto);
            if (!success)
            {
                ModelState.AddModelError("", "Failed to save product record.");
                return View(dto);
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var product = await _productRepo.GetProductByIdAsync(id);
            if (product == null)
                return RedirectToAction(nameof(Index));

            return View(product);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, ProductMasterDTO dto)
        {
            if (dto.ProductType == "Product")
            {
                dto.IsLandedCost = false;
            }

            if (dto.ProductType == "Service")
            {
                dto.ProductCategory = "Service";
                dto.ReorderLevel = 0;
            }

            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage);
                System.Diagnostics.Debug.WriteLine("Validation Errors: " + string.Join(" | ", errors));
                return View(dto);
            }

            var updated = await _productRepo.UpdateProductAsync(id, dto);

            if (!updated)
            {
                ModelState.AddModelError("", "Unable to update product record (database error).");
                System.Diagnostics.Debug.WriteLine($"Repository update failed for ProductId: {id}");
                return View(dto);
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> ToggleStatus(int id, bool isActive)
        {
            var result = await _productRepo.ToggleStatusAsync(id, isActive);

            if (result)
                return Json(new { success = true, message = "Status updated successfully!" });
            else
                return Json(new { success = false, message = "Failed to update status." });
        }
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _productRepo.DeleteProductAsync(id);

            if (!result)
                return Json(new { success = false, message = "Product not found." });

            return Json(new { success = true });
        }
    }
}