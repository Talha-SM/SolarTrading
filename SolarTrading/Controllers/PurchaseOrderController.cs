using Microsoft.AspNetCore.Mvc;
using SolarTrading.DTOs;
using SolarTrading.Helpers;
using SolarTrading.Interfaces;
using SolarTrading.Models;

namespace SolarTrading.Controllers
{
    public class PurchaseOrderController : Controller
    {
        private readonly IPurchaseOrderRepo _poRepo;
        private readonly IVendorRepo _vendorRepo;
        private readonly IRequestForQuotationRepo _rfqRepo;
        private readonly IProductRepo _productRepo;
        private readonly IGoodsReceiptRepo _grRepo;

        public PurchaseOrderController(
            IGoodsReceiptRepo grRepo,
            IPurchaseOrderRepo poRepo,
            IVendorRepo vendorRepo,
            IRequestForQuotationRepo rfqRepo,
            IProductRepo productRepo)
        {
            _poRepo = poRepo;
            _vendorRepo = vendorRepo;
            _rfqRepo = rfqRepo;
            _productRepo = productRepo;
            _grRepo = grRepo;
        }

        public async Task<IActionResult> Index()
        {
            var pos = await _poRepo.GetAllPurchaseOrderAsync();
            return View(pos);
        }

        // GET: Create
        [HttpGet]
        public async Task<IActionResult> Create(int? rfqId)
        {
            ViewBag.ActiveStep = "PO";   // ⭐ state highlight
            await PopulateDropdownsAsync();

            var rfqs = await _rfqRepo.GetAllRequestForQuotationAsync();

            var map = rfqs.ToDictionary(
                x => x.RFQId,
                x => new
                {
                    vendorId = x.VendorId,
                    orderDeadline = x.OrderDeadline.ToString("yyyy-MM-dd"), // ✅ Step 2: add confirmation date
                    lineItems = x.RequestForQuotationItem?.Select(li => new
                    {
                        productId = li.ProductId,
                        quantity = li.Quantity,
                        unitPrice = li.UnitPrice,
                        amount = li.Amount
                    }).ToList()
                });

            ViewBag.RFQMap = System.Text.Json.JsonSerializer.Serialize(map);
            ViewBag.SelectedRFQ = rfqId ?? 0;

            // ✅ Pass a new empty model
            var model = new PurchaseOrderHeaderDTO();

            if (rfqId.HasValue)
            {
              var rfq = await _rfqRepo.GetRequestForQuotationByIdAsync(rfqId.Value);
                if (rfq == null)
                    return RedirectToAction("Index");

                model.RFQId = rfq.RFQId;
                //model.ReferenceNo = rfq.ReferenceNo
                model.VendorId = rfq.VendorId;
                model.ConfirmationDate = rfq.OrderDeadline;
                model.Total = rfq.Total;
                model.LineItems = rfq.LineItems.Select(li => new PurchaseOrderItemLineItemsDTO
                {
                    ProductId = li.ProductId,
                    Quantity = li.Quantity,
                    UnitPrice = li.UnitPrice,
                    Amount = li.Amount
                }).ToList();
            }

            return View(model);

        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(PurchaseOrderHeaderDTO dto)
        {
            ViewBag.ActiveStep = "PO";

            if (!ModelState.IsValid)
            {
                await PopulateDropdownsAsync();
                return View(dto);
            }

            var created = await _poRepo.AddPurchaseOrderAsync(dto);

            if (!created)
            {
                await PopulateDropdownsAsync();
                ModelState.AddModelError("", "Failed to save PO.");
                return View(dto);
            }

            // ✅ After saving, retrieve the saved PO to get the generated POId
            var savedPO = await _poRepo.GetPurchaseOrderByIdAsync(dto.POId);

            if (savedPO == null)
            {
                await PopulateDropdownsAsync();
                ModelState.AddModelError("", "Failed to load saved PO.");
                return View(dto);
            }

            // Repopulate dropdowns for the view
            await PopulateDropdownsAsync();

            // Pass the saved PO back to the view
            // ✅ Redirect to Edit page of the newly created PO
            return RedirectToAction("Edit", new { id = savedPO.POId });
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var dto = await _poRepo.GetPurchaseOrderByIdAsync(id);
            if (dto == null)
                return RedirectToAction(nameof(Index));

            await PopulateDropdownsAsync(dto.RFQId);

            var rfqs = await _rfqRepo.GetAllRequestForQuotationAsync();

            var map = rfqs.ToDictionary(
                x => x.RFQId,
                x => new
                {
                    vendorId = x.VendorId,
                    orderDeadline = x.OrderDeadline.ToString("yyyy-MM-dd"),
                    lineItems = x.RequestForQuotationItem.Select(li => new
                    {
                        productId = li.ProductId,
                        quantity = li.Quantity,
                        unitPrice = li.UnitPrice,
                        amount = li.Amount
                    }).ToList()
                }
            );

            ViewBag.RFQMap = System.Text.Json.JsonSerializer.Serialize(map);

            // 4️⃣ View return
            return View(dto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, PurchaseOrderHeaderDTO dto)
        {
            if (!ModelState.IsValid)
            {
                await PopulateDropdownsAsync();
                return View(dto);
            }

            var updated = await _poRepo.UpdatePurchaseOrderAsync(id, dto);

            if (!updated.Success)
            {
                await PopulateDropdownsAsync();
                ModelState.AddModelError("", "Failed to update Purchase Order.");
                return View(dto);
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> ToggleStatus(int id, bool isActive)
        {
            var result = await _poRepo.ToggleStatusAsync(id, isActive);

            return Json(new
            {
                success = result,
                message = result ? "Status updated successfully!" : "Failed to update status."
            });
        }

        private async Task PopulateDropdownsAsync(int? selectedRFQId = null)
        {
            // Only active vendors
            var allVendors = await _vendorRepo.GetAllVendorAsync() ?? new List<tblVendorMaster>();
            ViewBag.Vendors = allVendors.Where(v => v.IsActive == EStatus1.Active).ToList();

            // Only active products
            var allProducts = await _productRepo.GetAllProductsAsync() ?? new List<tblProductMaster>();
            ViewBag.Products = allProducts.Where(p => p.IsActive == EStatus1.Active && p.CanBePurchased == true && p.ProductType == "Product").ToList();

            // RFQs (only OPEN RFQs)
            var rfqs = await _rfqRepo.GetAllRequestForQuotationAsync()
           ?? new List<tblRequestForQuotationHeader>();

            rfqs = rfqs
                .Where(x =>
                    x.IsActive == EStatus1.Posted ||
                    (selectedRFQId.HasValue && x.RFQId == selectedRFQId.Value)
                )
                .OrderByDescending(x => x.RFQId)
                .ToList();

            ViewBag.RFQs = rfqs;

        }


        [HttpGet]
        public async Task<IActionResult> GetByPO(int poId)
        {
            // POId se GR fetch karo
            var grList = await _grRepo.GetAllGoodsReceiptAsync();
            var gr = grList.FirstOrDefault(x => x.POId == poId); // POId match

            if (gr == null) return Json(null);

            return Json(new
            {
                GRId = gr.GRId,                     // actual GR primary key
                Status = gr.IsActive.ToString()     // Done / Active
            });
        }

    }
}
