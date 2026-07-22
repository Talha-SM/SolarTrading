using Microsoft.AspNetCore.Mvc;
using SolarTrading.DTOs;
using SolarTrading.Helpers;
using SolarTrading.Interfaces;

namespace SolarTrading.Controllers
{
    public class GoodsReceiptController : Controller
    {
        private readonly IGoodsReceiptRepo _grRepo;
        private readonly IRequestForQuotationRepo _rfqRepo;
        private readonly IVendorRepo _vendorRepo;
        private readonly IPurchaseOrderRepo _poRepo;
        private readonly IProductRepo _productRepo;
        private readonly IWarehouseRepo _warehouseRepo;

        public GoodsReceiptController(
            IRequestForQuotationRepo rfqRepo,
            IGoodsReceiptRepo grRepo,
            IVendorRepo vendorRepo,
            IPurchaseOrderRepo poRepo,
            IProductRepo productRepo,
            IWarehouseRepo warehouseRepo)
        {
            _rfqRepo = rfqRepo;
            _grRepo = grRepo;
            _vendorRepo = vendorRepo;
            _poRepo = poRepo;
            _productRepo = productRepo;
            _warehouseRepo = warehouseRepo;
        }

        // ---------------------------------------------------------
        // LIST ALL GOODS RECEIPT
        // ---------------------------------------------------------
        public async Task<IActionResult> Index()
        {
            var list = await _grRepo.GetAllGoodsReceiptAsync();
            return View(list);
        }

        // ---------------------------------------------------------
        // CREATE - GET
        // ---------------------------------------------------------
        [HttpGet]
        public async Task<IActionResult> Create(int? poId)
        {
            await PopulateDropdownsAsync();

            var purchaseOrders = await _poRepo.GetPostedPurchaseOrdersAsync();

            var poMap = new Dictionary<int, object>();

            foreach (var po in purchaseOrders)
            {
                var dto = await _poRepo.GetPurchaseOrderByIdAsync(po.POId);

                if (dto != null)
                {
                    poMap[po.POId] = new
                    {
                        vendorId = dto.VendorId,
                        confirmationDate = dto.ConfirmationDate.ToString("yyyy-MM-dd"),
                        lineItems = dto.LineItems.Select(li => new
                        {
                            productId = li.ProductId,
                            quantity = li.Quantity
                        }).ToList()
                    };
                }
            }

            ViewBag.POMap = System.Text.Json.JsonSerializer.Serialize(poMap);


            // ⭐ pass selected PO
            ViewBag.SelectedPO = poId.HasValue ? poId.Value.ToString() : "";

            return View();
        }


        // ---------------------------------------------------------
        // CREATE - POST
        // ---------------------------------------------------------
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(GoodsReceiptHeaderDTO dto)
        {
            if (!dto.POId.HasValue)
            {
                ModelState.AddModelError("", "Purchase Order is required.");
                await PopulateDropdownsAsync();
                return View(dto);
            }

            var po = await _poRepo.GetPurchaseOrderByIdAsync(dto.POId.Value);

            if (po == null)
            {
                ModelState.AddModelError("", "Invalid Purchase Order.");
                await PopulateDropdownsAsync();
                return View(dto);
            }

            if (!ModelState.IsValid)
            {
                await PopulateDropdownsAsync();
                return View(dto);
            }


            try
            {
                await _grRepo.AddGoodsReceiptAsync(dto);
            }
            catch (Exception ex)
            {
                ViewData["AlertType"] = "error";
                ViewData["AlertTitle"] = "Goods Receipt Failed";
                ViewData["AlertMessage"] = ex.Message;

                await PopulateDropdownsAsync();
                return View(dto);
            }



            // 🔥 Update RFQ status to GoodReceipt
            if (po.RFQId.HasValue)
            {
                await _rfqRepo.SetStatusAsync(po.RFQId.Value, EStatus1.GoodReceipt);
            }

            // 🔥 Update PO status to GoodReceipt
            await _poRepo.SetStatusAsync(dto.POId.Value, EStatus1.GoodReceipt);

            // 🔥 Update GR status to Done
            await _grRepo.SetStatusAsync(dto.GRPOId, EStatus1.Done);

            // 🔁 Redirect to PO Edit screen
            return RedirectToAction("Edit", "PurchaseOrder", new { id = dto.POId.Value });
        }

        // ---------------------------------------------------------
        // EDIT - GET
        // ---------------------------------------------------------
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            await PopulateDropdownsAsync();

            var dto = await _grRepo.GetGoodsReceiptByIdAsync(id);
            if (dto == null)
                return RedirectToAction(nameof(Index));

            // ⭐ Selected PO reference for displaying in readonly input
            var po = await _poRepo.GetPurchaseOrderByIdAsync(dto.POId.Value);
            if (po != null)
            {
                ViewBag.SelectedPORef = po.ReferenceNo; // For PO display
                dto.VendorName = (await _vendorRepo.GetVendorByIdAsync(po.VendorId))?.VendorName ?? ""; // Vendor name readonly

                // Warehouse name from all warehouses
                var allWarehouses = await _warehouseRepo.GetAllWarehousesAsync();
                dto.WarehouseName = allWarehouses
                                    .FirstOrDefault(w => w.WarehouseId == dto.WarehouseId)
                                    ?.WarehouseName ?? "";
            }

            // LineItems: fill ProductName for display
            var allProducts = await _productRepo.GetAllProductsAsync();
            foreach (var li in dto.LineItems)
            {
                li.ProductName = allProducts
                                 .FirstOrDefault(p => p.ProductId == li.ProductId)
                                 ?.ProductName ?? "";
            }

            return View(dto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, GoodsReceiptHeaderDTO dto)
        {
            if (!ModelState.IsValid)
            {
                LogModelStateErrors();
                await PopulateDropdownsAsync();
                return View(dto);
            }

            var updated = await _grRepo.UpdateGoodsReceiptAsync(id, dto);

            if (!updated.Success)
            {
                ModelState.AddModelError("", "Failed to update Goods Receipt.");
                await PopulateDropdownsAsync();
                return View(dto);
            }

            // 🔥 Set GR status to Done ONLY if PO status changes from Posted → GoodReceipt
            var po = await _poRepo.GetPurchaseOrderByIdAsync(dto.POId.Value);
            if (po != null && po.IsActive == EStatus1.Posted)
            {
                await _poRepo.SetStatusAsync(po.POId, EStatus1.GoodReceipt);
                await _grRepo.SetStatusAsync(dto.GRPOId, EStatus1.Done);
            }

            return RedirectToAction(nameof(Index));
        }


        // ---------------------------------------------------------
        // TOGGLE STATUS (AJAX)
        // ---------------------------------------------------------
        [HttpPost]
        public async Task<IActionResult> ToggleStatus(int id, bool isActive)
        {
            var result = await _grRepo.ToggleStatusAsync(id, isActive);

            return Json(new
            {
                success = result,
                message = result ? "Status updated successfully!" : "Failed to update status."
            });
        }

        // ---------------------------------------------------------
        // DROPDOWNS
        // ---------------------------------------------------------
        private async Task PopulateDropdownsAsync()
        {
            ViewBag.Vendors = await _vendorRepo.GetAllVendorAsync();
            var purchaseOrders = await _poRepo.GetPostedPurchaseOrdersAsync();
            ViewBag.PurchaseOrders = purchaseOrders;
            ViewBag.Products = await _productRepo.GetAllProductsAsync();
            ViewBag.Warehouses = await _warehouseRepo.GetAllWarehousesAsync();

            // Build PO -> items map (POId -> { vendorId, lineItems: [{ productId, quantity }] })
            var poMap = new Dictionary<int, object>();
            foreach (var po in purchaseOrders)
            {
                var dto = await _poRepo.GetPurchaseOrderByIdAsync(po.POId);
                if (dto != null)
                {
                    poMap[po.POId] = new
                    {
                        vendorId = dto.VendorId,
                        lineItems = dto.LineItems.Select(li => new
                        {
                            productId = li.ProductId,
                            quantity = li.Quantity
                        }).ToList()
                    };
                }
            }

            ViewBag.POMap = System.Text.Json.JsonSerializer.Serialize(poMap);
        }


        // ---------------------------------------------------------
        // LOG MODELSTATE ERRORS
        // ---------------------------------------------------------
        private void LogModelStateErrors()
        {
            var errors = ModelState.Values
                .SelectMany(v => v.Errors)
                .Select(e => e.ErrorMessage)
                .ToList();

            if (errors.Any())
            {
                System.Diagnostics.Debug.WriteLine(
                    "GoodsReceipt Validation Errors: " + string.Join(" | ", errors)
                );
            }
        }

    }
}
