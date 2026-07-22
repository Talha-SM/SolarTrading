using Microsoft.AspNetCore.Mvc;
using SolarTrading.DTOs;
using SolarTrading.Interfaces;
using SolarTrading.Models;
using SolarTrading.Helpers;

namespace SolarTrading.Controllers
{
    public class VendorBillController : Controller
    {
        private readonly IVendorBillRepo _billRepo;
        private readonly IRequestForQuotationRepo _rfqRepo;
        private readonly IVendorRepo _vendorRepo;
        private readonly IPurchaseOrderRepo _poRepo;
        private readonly IGoodsReceiptRepo _grRepo;
        private readonly IProductRepo _productRepo;

        public VendorBillController(
            IVendorBillRepo billRepo,
            IRequestForQuotationRepo rfqRepo,
            IVendorRepo vendorRepo,
            IPurchaseOrderRepo poRepo,
            IGoodsReceiptRepo grRepo,
            IProductRepo productRepo)
        {
            _rfqRepo = rfqRepo;
            _billRepo = billRepo;
            _vendorRepo = vendorRepo;
            _poRepo = poRepo;
            _grRepo = grRepo;
            _productRepo = productRepo;
        }

        public async Task<IActionResult> Index()
        {
            var bills = await _billRepo.GetAllVendorBillsAsync();
            return View(bills);
        }

        [HttpGet]
        public async Task<IActionResult> Create(int? poId)
        {
            await PopulateDropdownsAsync();

            var goodReceiptPOs = (await _poRepo.GetAllPurchaseOrderAsync())
                .Where(po => po.IsActive == EStatus1.GoodReceipt)
                .ToList();

            var poMap = new Dictionary<int, object>();

            foreach (var po in goodReceiptPOs)
            {
                var dto = await _poRepo.GetPurchaseOrderByIdAsync(po.POId); // DTO

                poMap[po.POId] = new
                {
                    vendorId = dto.VendorId,
                    total = dto.Total,
                    //billDate = DateTime.Today.ToString("yyyy-MM-dd"),
                    lineItems = dto.LineItems.Select(li => new
                    {
                        productId = li.ProductId,
                        quantity = li.Quantity,
                        unitPrice = li.UnitPrice,
                        amount = li.Amount
                    }).ToList()
                };
            }

            ViewBag.POMap = System.Text.Json.JsonSerializer.Serialize(poMap);
            ViewBag.PurchaseOrders = goodReceiptPOs;
            ViewBag.SelectedPO = poId ?? 0;

            var model = new VendorBillHeaderDTO
            {
                //BillDate = DateTime.Today,
                LineItems = new()
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(VendorBillHeaderDTO dto)
            {
            if (!ModelState.IsValid)
            {
                await PopulateDropdownsAsync();
                return View(dto);
            }

            var po = await _poRepo.GetPurchaseOrderByIdAsync(dto.POId);

            if (po == null)
            {
                ModelState.AddModelError("", "Invalid Purchase Order.");
                await PopulateDropdownsAsync();
                return View(dto);
            }

            var result = await _billRepo.AddVendorBillAsync(dto);

            if (!result)
            {
                ModelState.AddModelError("", "Failed to create bill.");
                await PopulateDropdownsAsync();
                return View(dto);
            }

            // 🔥 Update RFQ status to GoodReceipt
            if (po.RFQId.HasValue)
            {
                await _rfqRepo.SetStatusAsync(po.RFQId.Value, EStatus1.Billed);
            }

            // 🔥 Update PO status to GoodReceipt
            await _poRepo.SetStatusAsync(dto.POId, EStatus1.Billed);

            // 🔥 Update GR status to Done
            await _billRepo.SetStatusAsync(dto.BillId, EStatus1.UnPaid);

            return RedirectToAction("Create", "Payment", new { vendorBillId = dto.BillId });
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            await PopulateDropdownsAsync();

            var dto = await _billRepo.GetVendorBillByIdAsync(id);
            if (dto == null) return RedirectToAction(nameof(Index));

            dto.IsPaid = (dto.IsActive == EStatus1.Paid); // ya bool check from D
            // Determine if BillDate should be editable
            ViewBag.IsEditable = dto.IsActive == EStatus1.UnPaid;

            // Load GRs to display PO info
            var poList = await _poRepo.GetAllPurchaseOrderAsync(); // or whatever method you use

            var poWithVendor = new List<dynamic>();
            foreach (var po in poList)
            {
                var vendor = await _vendorRepo.GetVendorByIdAsync(po.VendorId);
                poWithVendor.Add(new
                {
                    po.POId,
                    po.ReferenceNo,
                    VendorName = vendor?.VendorName ?? ""
                });
            }

            ViewBag.PurchaseOrders = poWithVendor;

            return View(dto);
        }



        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, VendorBillHeaderDTO dto)
        {
            if (!ModelState.IsValid)
            {
                await PopulateDropdownsAsync();
                return View(dto);
            }

            // Sirf allow update if status = UnPaid
            var existing = await _billRepo.GetVendorBillByIdAsync(id);
            if (existing.IsActive != EStatus1.UnPaid)
            {
                ModelState.AddModelError("", "Only UnPaid bills can be edited.");
                await PopulateDropdownsAsync();
                return View(dto);
            }

            var updated = await _billRepo.UpdateVendorBillAsync(id, dto);

            if (!updated.Success)
            {
                ModelState.AddModelError("", "Failed to update bill.");
                await PopulateDropdownsAsync();
                return View(dto);
            }

            return RedirectToAction(nameof(Index));
        }


        [HttpPost]
        public async Task<IActionResult> ToggleStatus(int id, int isActive)
        {
            var result = await _billRepo.ToggleStatusAsync(id, isActive);

            return Json(new
            {
                success = result,
                message = result ? "Status updated!" : "Failed to update."
            });
        }

        private async Task PopulateDropdownsAsync()
        {
            var grList = await _grRepo.GetAllGoodsReceiptAsync() ?? new List<tblGoodsReceiptHeader>();

            ViewBag.GoodsReceipts = grList.Select(gr => new
            {
                gr.GRId,
                gr.VendorId,
                gr.POId,
                gr.ReferenceNo,
                LineItemsJson = System.Text.Json.JsonSerializer.Serialize(
                    (gr.GoodsReceiptItem ?? new List<tblGoodsReceiptItem>())
                        .Select(li => new { li.ProductId, li.Quantity })
                        .ToList()
                )
            }).ToList();

            // Filter Sales Orders with DeliveryNote status
            var GRList = (await _poRepo.GetAllPurchaseOrderAsync())
                .Where(po => po.IsActive == EStatus1.GoodReceipt)
                .ToList();
            ViewBag.PurchaseOrders = GRList;

            ViewBag.Vendors = await _vendorRepo.GetAllVendorAsync() ?? new List<tblVendorMaster>();
            ViewBag.Products = await _productRepo.GetAllProductsAsync() ?? new List<tblProductMaster>();


            var poMap = new Dictionary<int, object>();

            foreach (var po in GRList)
            {
                var dto = await _poRepo.GetPurchaseOrderByIdAsync(po.POId); // DTO

                poMap[po.POId] = new
                {
                    vendorId = dto.VendorId,
                    total = dto.Total,
                    //billDate = DateTime.Today.ToString("yyyy-MM-dd"),
                    lineItems = dto.LineItems.Select(li => new
                    {
                        productId = li.ProductId,
                        quantity = li.Quantity,
                        unitPrice = li.UnitPrice,
                        amount = li.Amount
                    }).ToList()
                };
            }

            ViewBag.POMap = System.Text.Json.JsonSerializer.Serialize(poMap);
        }




    }
}
