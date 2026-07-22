using Microsoft.AspNetCore.Mvc;
using SolarTrading.DTOs;
using SolarTrading.Helpers;
using SolarTrading.Interfaces;
using SolarTrading.Repositories;

namespace SolarTrading.Controllers
{
    public class DeliveryNoteController : Controller
    {
        private readonly IDeliveryNoteRepo _dnRepo;
        private readonly ISalesQuotationRepo _sqRepo;
        private readonly ICustomerRepo _customerRepo;
        private readonly ISalesOrderRepo _soRepo;
        private readonly IProductRepo _productRepo;
        private readonly IWarehouseRepo _warehouseRepo;

        public DeliveryNoteController(
            ISalesQuotationRepo sqRepo,
            IDeliveryNoteRepo dnRepo,
            ICustomerRepo customerRepo,
            ISalesOrderRepo soRepo,
            IProductRepo productRepo,
            IWarehouseRepo warehouseRepo)
        {
            _sqRepo = sqRepo;
            _dnRepo = dnRepo;
            _customerRepo = customerRepo;
            _soRepo = soRepo;
            _productRepo = productRepo;
            _warehouseRepo = warehouseRepo;
        }
        public async Task<IActionResult> Index()
        {
            var list = await _dnRepo.GetAllDeliveryNoteAsync();
            return View(list);
        }

        [HttpGet]
        public async Task<IActionResult> Create(int? soId)
        {
            await PopulateDropdownsAsync();

            var salesOrders = await _soRepo.GetPostedSalesOrdersAsync();

            var poMap = new Dictionary<int, object>();

            foreach (var po in salesOrders)
            {
                var dto = await _soRepo.GetSalesOrderByIdAsync(po.SOId);

                if (dto != null)
                {
                    poMap[po.SOId] = new
                    {
                        customerId = dto.CustomerId,
                        orderDate = dto.OrderDate.ToString("yyyy-MM-dd"),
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
            ViewBag.SelectedSO = soId ?? 0;

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(DeliveryNoteHeaderDTO dto)
        {
            if (!dto.SOId.HasValue)
            {
                ModelState.AddModelError("", "Sales Order is required.");
                await PopulateDropdownsAsync();

                ViewBag.SelectedSO = dto.SOId ?? 0; // 🔥 ADD THIS

                return View(dto);
            }


            var so = await _soRepo.GetSalesOrderByIdAsync(dto.SOId.Value);

            if (so == null)
            {
                ModelState.AddModelError("", "Invalid Sales Order.");
                await PopulateDropdownsAsync();
                return View(dto);
            }

            if (!ModelState.IsValid)
            {
                await PopulateDropdownsAsync();

                // 🔥 VERY IMPORTANT — PRESERVE STATE LIKE GR
                ViewBag.SelectedSO = dto.SOId ?? 0;

                return View(dto);
            }

            try
            {
                await _dnRepo.AddDeliveryNoteAsync(dto);
            }
            catch (Exception ex)
            {
                ViewData["AlertType"] = "error";
                ViewData["AlertTitle"] = "Delivery Failed";
                ViewData["AlertMessage"] = ex.Message;

                await PopulateDropdownsAsync();
                return View(dto);
            }



            // 🔥 Update SQ status to DeliveryNote
            if (so.SQId.HasValue)
            {
                await _sqRepo.SetStatusAsync(so.SQId.Value, EStatus1.DeliveryNote);
            }

            // 🔥 Update PO status to DeliveryNote
            await _soRepo.SetStatusAsync(dto.SOId.Value, EStatus1.DeliveryNote);

            // 🔥 Update GR status to Done
            await _dnRepo.SetStatusAsync(dto.DNId, EStatus1.Done);

            // 🔁 Redirect to so Edit screen
            return RedirectToAction("Edit", "SalesOrder", new { id = dto.SOId.Value });
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            await PopulateDropdownsAsync();

            var dto = await _dnRepo.GetDeliveryNoteByIdAsync(id);
            if (dto == null)
                return RedirectToAction(nameof(Index));

            // ⭐ Selected SO reference for displaying in readonly input
            var so = await _soRepo.GetSalesOrderByIdAsync(dto.SOId.Value);
            if (so != null)
            {
                ViewBag.SelectedSORef = so.ReferenceNo; // For PO display
                dto.CustomerName = (await _customerRepo.GetCustomerByIdAsync(so.CustomerId))?.CustomerName ?? ""; // Vendor name readonly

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
        public async Task<IActionResult> Edit(int id, DeliveryNoteHeaderDTO dto)
        {
            if (!ModelState.IsValid)
            {
                LogModelStateErrors();
                await PopulateDropdownsAsync();
                return View(dto);
            }

            var updated = await _dnRepo.UpdateDeliveryNoteAsync(id, dto);

            if (!updated.Success)
            {
                ModelState.AddModelError("", "Failed to update Goods Receipt.");
                await PopulateDropdownsAsync();
                return View(dto);
            }

            // 🔥 Set GR status to Done ONLY if so status changes from Posted → DeliveryNote
            var so = await _soRepo.GetSalesOrderByIdAsync(dto.SOId.Value);
            if (so != null && so.IsActive == EStatus1.Posted)
            {
                await _soRepo.SetStatusAsync(so.SOId, EStatus1.DeliveryNote);
                await _dnRepo.SetStatusAsync(dto.DNId, EStatus1.Done);
            }

            return RedirectToAction(nameof(Index));
        }


        [HttpPost]
        public async Task<IActionResult> ToggleStatus(int id, bool isActive)
        {
            var result = await _dnRepo.ToggleStatusAsync(id, isActive);

            return Json(new
            {
                success = result,
                message = result ? "Status updated successfully!" : "Failed to update status."
            });
        }

        private async Task PopulateDropdownsAsync()
        {
            ViewBag.Customers = await _customerRepo.GetAllCustomerAsync();
            var salesOrders = await _soRepo.GetPostedSalesOrdersAsync();
            ViewBag.SalesOrders = salesOrders;
            ViewBag.Products = await _productRepo.GetAllProductsAsync();
            ViewBag.Warehouses = await _warehouseRepo.GetAllWarehousesAsync();

            // Build PO -> items map (SOId -> { CustomerId, lineItems: [{ productId, quantity }] })
            var poMap = new Dictionary<int, object>();
            foreach (var po in salesOrders)
            {
                var dto = await _soRepo.GetSalesOrderByIdAsync(po.SOId);
                if (dto != null)
                {
                    poMap[po.SOId] = new
                    {
                        customerId = dto.CustomerId,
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


        private void LogModelStateErrors()
        {
            var errors = ModelState.Values
                .SelectMany(v => v.Errors)
                .Select(e => e.ErrorMessage)
                .ToList();

            if (errors.Any())
            {
                System.Diagnostics.Debug.WriteLine(
                    "DeliveryNote Validation Errors: " + string.Join(" | ", errors)
                );
            }
        }

    }
}
