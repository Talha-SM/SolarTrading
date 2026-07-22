using Microsoft.AspNetCore.Mvc;
using SolarTrading.DTOs;
using SolarTrading.Helpers;
using SolarTrading.Interfaces;
using SolarTrading.Models;

namespace SolarTrading.Controllers
{
    public class SalesOrderController : Controller
    {
        private readonly ISalesOrderRepo _soRepo;
        private readonly ICustomerRepo _customerRepo;
        private readonly ISalesQuotationRepo _sqRepo;
        private readonly IProductRepo _productRepo;
        private readonly IDeliveryNoteRepo _dnRepo;
        private readonly IInvoiceRepo _invRepo;

        public SalesOrderController(
            IDeliveryNoteRepo dnRepo,
            ISalesOrderRepo poRepo,
            ICustomerRepo customerRepo,
            ISalesQuotationRepo rfqRepo,
            IProductRepo productRepo,
            IInvoiceRepo invRepo)  // add this
                {
                    _soRepo = poRepo;
                    _customerRepo = customerRepo;
                    _sqRepo = rfqRepo;
                    _productRepo = productRepo;
                    _dnRepo = dnRepo;
                    _invRepo = invRepo;  // assign
                }
        public async Task<IActionResult> Index()
        {
            var sos = await _soRepo.GetAllSalesOrderAsync();
            return View(sos);
        }

        // GET: Create
        [HttpGet]
        public async Task<IActionResult> Create(int? sqId)
        {
            ViewBag.ActiveStep = "SO";   // ⭐ state highlight
            await PopulateDropdownsAsync();

            var rfqs = await _sqRepo.GetAllSalesQuotationAsync();

            var map = rfqs.ToDictionary(
                x => x.SQId,
                x => new
                {
                    customerId = x.CustomerId,
                    orderDate = x.QuotationDate.ToString("yyyy-MM-dd"), // ✅ Step 2: add confirmation date
                    lineItems = x.SalesQuotationItem?.Select(li => new
                    {
                        productId = li.ProductId,
                        quantity = li.Quantity,
                        unitPrice = li.UnitPrice,
                        amount = li.Amount
                    }).ToList()
                });

            ViewBag.RFQMap = System.Text.Json.JsonSerializer.Serialize(map);
            ViewBag.SelectedRFQ = sqId ?? 0;

            // ✅ Pass a new empty model
            var model = new SalesOrderHeaderDTO();

            if (sqId.HasValue)
            {
                var rfq = await _sqRepo.GetSalesQuotationByIdAsync(sqId.Value);
                if (rfq == null)
                    return RedirectToAction("Index");

                model.SQId = rfq.SQId;
                //model.ReferenceNo = rfq.ReferenceNo
                model.CustomerId = rfq.CustomerId;
                model.OrderDate = rfq.QuotationDate;
                model.Total = rfq.Total;
                model.LineItems = rfq.LineItems.Select(li => new SalesOrderItemLineItemsDTO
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
        public async Task<IActionResult> Create(SalesOrderHeaderDTO dto)
        {
            ViewBag.ActiveStep = "SO";

            if (!ModelState.IsValid)
            {
                await PopulateDropdownsAsync();
                return View(dto);
            }

            var created = await _soRepo.AddSalesOrderAsync(dto);

            if (!created)
            {
                await PopulateDropdownsAsync();
                ModelState.AddModelError("", "Failed to save SO.");
                return View(dto);
            }

            // ✅ After saving, retrieve the saved SO to get the generated soId
            var savedSO = await _soRepo.GetSalesOrderByIdAsync(dto.SOId);

            if (savedSO == null)
            {
                await PopulateDropdownsAsync();
                ModelState.AddModelError("", "Failed to load saved PO.");
                return View(dto);
            }

            // Repopulate dropdowns for the view
            await PopulateDropdownsAsync();

            return RedirectToAction("Edit", new { id = savedSO.SOId });
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            // 1️⃣ Pehle PO load karo
            var dto = await _soRepo.GetSalesOrderByIdAsync(id);
            if (dto == null)
                return RedirectToAction(nameof(Index));

            // 2️⃣ Ab dropdowns populate karo (SQId ke sath)
            await PopulateDropdownsAsync(dto.SQId);

            // 3️⃣ RFQ Map build karo (JS ke liye)
            var rfqs = await _sqRepo.GetAllSalesQuotationAsync();

            var map = rfqs.ToDictionary(
                x => x.SQId,
                x => new
                {
                    customerId = x.CustomerId,
                    orderDate = x.QuotationDate.ToString("yyyy-MM-dd"),
                    lineItems = x.SalesQuotationItem.Select(li => new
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
        public async Task<IActionResult> Edit(int id, SalesOrderHeaderDTO dto)
        {
            if (!ModelState.IsValid)
            {
                await PopulateDropdownsAsync();
                return View(dto);
            }

            var updated = await _soRepo.UpdateSalesOrderAsync(id, dto);

            if (!updated.Success)
            {
                await PopulateDropdownsAsync();
                ModelState.AddModelError("", "Failed to update Sales Order.");
                return View(dto);
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> ToggleStatus(int id, bool isActive)
        {
            var result = await _soRepo.ToggleStatusAsync(id, isActive);

            return Json(new
            {
                success = result,
                message = result ? "Status updated successfully!" : "Failed to update status."
            });
        }

        private async Task PopulateDropdownsAsync(int? selectedSQId = null)
        {
            // Only active Customers
            var allCustomers = await _customerRepo.GetAllCustomerAsync() ?? new List<tblCustomerMaster>();
            ViewBag.Customers = allCustomers.Where(v => v.IsActive == EStatus1.Active).ToList();

            // Only active products
            var allProducts = await _productRepo.GetAllProductsAsync() ?? new List<tblProductMaster>();
            ViewBag.Products = allProducts.Where(p => p.IsActive == EStatus1.Active).ToList();

            // RFQs (only OPEN RFQs)
            var rfqs = await _sqRepo.GetAllSalesQuotationAsync()
           ?? new List<tblSalesQuotationHeader>();

            rfqs = rfqs
                .Where(x =>
                    x.IsActive == EStatus1.Posted ||
                    (selectedSQId.HasValue && x.SQId == selectedSQId.Value)
                )
                .OrderByDescending(x => x.SQId)
                .ToList();

            ViewBag.SQs = rfqs;

        }


        [HttpGet]
        public async Task<IActionResult> GetBySO(int soId)
        {
            // soId se DN fetch karo
            var dnList = await _dnRepo.GetAllDeliveryNoteAsync();
            var dn = dnList.FirstOrDefault(x => x.SOId == soId); // soId match

            if (dn == null) return Json(null);

            return Json(new
            {
                DNId = dn.DNId,                     // actual DN primary key
                Status = dn.IsActive.ToString()     // Done / Active
            });
        }

        //[HttpGet]
        //public async Task<IActionResult> GetInvoiceStatus(int soId)
        //{
        //    var invoice = await _invRepo.GetInvoiceByIdAsync(soId); // Repo me SOId se invoice fetch
        //    if (invoice != null)
        //    {
        //        return Json(new { status = "Done", InvId = invoice.InvId });
        //    }
        //    return Json(new { status = "Pending" });
        //}



    }
}
