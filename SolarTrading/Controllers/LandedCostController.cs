using Microsoft.AspNetCore.Mvc;
using SolarTrading.DTOs;
using SolarTrading.Helpers;
using SolarTrading.Interfaces;
using SolarTrading.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;

namespace SolarTrading.Controllers
{
    public class LandedCostController : Controller
    {
        private readonly ILandedCostRepo _lcRepo;
        private readonly IWarehouseRepo _warehouseRepo;
        private readonly IVendorBillRepo _billRepo;
        private readonly IProductRepo _productRepo;
        private readonly IGoodsReceiptRepo _goodsReceiptRepo;


        public LandedCostController(
            ILandedCostRepo lcRepo,
            IWarehouseRepo warehouseRepo,
            IVendorBillRepo billRepo,
            IProductRepo productRepo,
            IGoodsReceiptRepo goodsReceiptRepo)
        {
            _lcRepo = lcRepo;
            _warehouseRepo = warehouseRepo;
            _billRepo = billRepo;
            _productRepo = productRepo;
            _goodsReceiptRepo = goodsReceiptRepo;
        }


        public async Task<IActionResult> Index()
        {
            var list = await _lcRepo.GetAllLandedCostsAsync();
            return View(list);
        }


        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await PopulateDropdownsAsync();

            var grMap = (await _goodsReceiptRepo.GetAllGoodsReceiptAsync())
                .Where(gr => gr.GoodsReceiptItem != null && gr.GoodsReceiptItem.Any())
                .ToDictionary(
                    gr => gr.GRId,
                    gr => gr.GoodsReceiptItem.Select(i => new {
                        productId = i.ProductId,
                        cost = 0
                    }).ToList()
                );

            ViewBag.GRMap = JsonSerializer.Serialize(grMap);

            var dto = new LandedCostDTO
            {
                CostDate = DateTime.Today  // sets today as default
            };

            return View(new LandedCostDTO());
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(LandedCostDTO dto)
        {
            if (!ModelState.IsValid)
            {
                LogModelStateErrors();
                await PopulateDropdownsAsync();

                // 🔥 MUST REBUILD GRMap
                var grMap = (await _goodsReceiptRepo.GetAllGoodsReceiptAsync())
                    .Where(gr => gr.GoodsReceiptItem != null && gr.GoodsReceiptItem.Any())
                    .ToDictionary(
                        gr => gr.GRId,
                        gr => gr.GoodsReceiptItem.Select(i => new {
                            productId = i.ProductId,
                            cost = 0
                        }).ToList()
                    );

                ViewBag.GRMap = JsonSerializer.Serialize(grMap);

                return View(dto);
            }

            var result = await _lcRepo.AddLandedCostAsync(dto);

            if (!result)
            {
                ModelState.AddModelError("", "Failed to create Landed Cost.");
                await PopulateDropdownsAsync();

                // 🔥 SAME HERE
                var grMap = (await _goodsReceiptRepo.GetAllGoodsReceiptAsync())
                    .Where(gr => gr.GoodsReceiptItem != null && gr.GoodsReceiptItem.Any())
                    .ToDictionary(
                        gr => gr.GRId,
                        gr => gr.GoodsReceiptItem.Select(i => new {
                            productId = i.ProductId,
                            cost = 0
                        }).ToList()
                    );

                ViewBag.GRMap = JsonSerializer.Serialize(grMap);

                return View(dto);
            }

            return RedirectToAction(nameof(Index));
        }


        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            await PopulateDropdownsAsync();

            var dto = await _lcRepo.GetLandedCostByIdAsync(id);
            if (dto == null)
                return RedirectToAction(nameof(Index));

            return View(dto);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, LandedCostDTO dto)
        {
            if (!ModelState.IsValid)
            {
                LogModelStateErrors();
                await PopulateDropdownsAsync();
                return View(dto);
            }

            var updated = await _lcRepo.UpdateLandedCostAsync(id, dto);

            if (!updated)
            {
                ModelState.AddModelError("", "Failed to update Landed Cost.");
                await PopulateDropdownsAsync();
                return View(dto);
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> ToggleStatus(int id, int isActive)
        {
            var result = await _lcRepo.ToggleStatusAsync(id, isActive);

            return Json(new
            {
                success = result,
                message = result ? "Status updated successfully!" : "Failed to update status."
            });
        }

        private async Task PopulateDropdownsAsync()
        {
            ViewBag.GoodReceipts = await _goodsReceiptRepo.GetAllGoodsReceiptAsync()
                                    ?? new List<tblGoodsReceiptHeader>();

            //ViewBag.Products = await _productRepo.GetAllProductsAsync()
            //                    ?? new List<tblProductMaster>();
            var allProducts = await _productRepo.GetAllProductsAsync() ?? new List<tblProductMaster>();
            ViewBag.Products = allProducts.Where(p => p.IsActive == EStatus1.Active && p.ProductType == "Service" && p.IsLandedCost == true).ToList();
        }

        private void LogModelStateErrors()
        {
            var errors = ModelState.Values
                .SelectMany(v => v.Errors)
                .Select(e => e.ErrorMessage)
                .ToList();

            if (errors.Any())
            {
                System.Diagnostics.Debug.WriteLine(
                    "LandedCost Validation Errors: " + string.Join(" | ", errors)
                );
            }
        }
    }
}
