using Microsoft.AspNetCore.Mvc;
using SolarTrading.DTOs;
using SolarTrading.Helpers;
using SolarTrading.Interfaces;
using SolarTrading.Models;
using SolarTrading.Repositories;

namespace SolarTrading.Controllers
{
    public class InvoiceController : Controller
    {
        private readonly IInvoiceRepo _invRepo;
        private readonly ISalesQuotationRepo _sqRepo;
        private readonly ICustomerRepo _customerRepo;
        private readonly ISalesOrderRepo _soRepo;
        private readonly IDeliveryNoteRepo _dnRepo;
        private readonly IProductRepo _productRepo;

        public InvoiceController(
            IInvoiceRepo invRepo,
            ISalesQuotationRepo sqRepo,
            ICustomerRepo customerRepo,
            ISalesOrderRepo soRepo,
            IDeliveryNoteRepo dnRepo,
            IProductRepo productRepo)
        {
            _sqRepo = sqRepo;
            _invRepo = invRepo;
            _customerRepo = customerRepo;
            _soRepo = soRepo;
            _dnRepo = dnRepo;
            _productRepo = productRepo;
        }

        public async Task<IActionResult> Index()
        {
            var inv = await _invRepo.GetAllInvoicesAsync();
            return View(inv);
        }

        [HttpGet]
        public async Task<IActionResult> Create(int? soId)
        {
            await PopulateDropdownsAsync();

            var deliveryNotes = (await _soRepo.GetAllSalesOrderAsync())
                .Where(po => po.IsActive == EStatus1.DeliveryNote)
                .ToList();

            var poMap = new Dictionary<int, object>();

            foreach (var po in deliveryNotes)
            {
                var dto = await _soRepo.GetSalesOrderByIdAsync(po.SOId); // DTO

                poMap[po.SOId] = new
                {
                    customerId = dto.CustomerId,
                    total = dto.Total,
                    //invDate = DateTime.Today.ToString("yyyy-MM-dd"),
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
            ViewBag.SalesOrders = deliveryNotes;
            ViewBag.SelectedPO = soId ?? 0;

            var model = new InvoiceDTO
            {
                //invDate = DateTime.Today,
                LineItems = new()
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(InvoiceDTO dto)
        {
            if (!ModelState.IsValid)
            {
                await PopulateDropdownsAsync();
                return View(dto);
            }

            var so = await _soRepo.GetSalesOrderByIdAsync(dto.SOId);

            if (so == null)
            {
                ModelState.AddModelError("", "Invalid Sales Order.");
                await PopulateDropdownsAsync();
                return View(dto);
            }

            var result = await _invRepo.AddInvoiceAsync(dto);

            if (!result)
            {
                ModelState.AddModelError("", "Failed to create inv.");
                await PopulateDropdownsAsync();
                return View(dto);
            }

            if (so.SQId.HasValue)
            {
                await _sqRepo.SetStatusAsync(so.SQId.Value, EStatus1.Invoiced);
            }

            await _soRepo.SetStatusAsync(dto.SOId, EStatus1.Invoiced);

            await _invRepo.SetStatusAsync(dto.InvId, EStatus1.UnPaid);

            return RedirectToAction("Create", "OutgoingPayment", new { invoiceId = dto.InvId });
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            await PopulateDropdownsAsync();

            var dto = await _invRepo.GetInvoiceByIdAsync(id);
            if (dto == null) return RedirectToAction(nameof(Index));
            dto.IsPaid = (dto.IsActive == EStatus1.Paid); // ya bool check from D
            // Determine if BillDate should be editable
            ViewBag.IsEditable = dto.IsActive == EStatus1.UnPaid;

            // Load GRs to display PO info
            var poList = await _soRepo.GetAllSalesOrderAsync(); // or whatever method you use

            var soWithCustomer = new List<dynamic>();
            foreach (var so in poList)
            {
                var customer = await _customerRepo.GetCustomerByIdAsync(so.CustomerId);
                soWithCustomer.Add(new
                {
                    so.SOId,
                    so.ReferenceNo,
                    CustomerName = customer?.CustomerName ?? ""
                });
            }

            ViewBag.SalesOrders = soWithCustomer;

            return View(dto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, InvoiceDTO dto)
        {
            if (!ModelState.IsValid)
            {
                await PopulateDropdownsAsync();
                return View(dto);
            }

            // Sirf allow update if status = UnPaid
            var existing = await _invRepo.GetInvoiceByIdAsync(id);
            if (existing.IsActive != EStatus1.UnPaid)
            {
                ModelState.AddModelError("", "Only UnPaid invoice can be edited.");
                await PopulateDropdownsAsync();
                return View(dto);
            }

            var updated = await _invRepo.UpdateInvoiceAsync(id, dto);

            if (!updated.Success)
            {
                ModelState.AddModelError("", "Failed to update inv.");
                await PopulateDropdownsAsync();
                return View(dto);
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> ToggleStatus(int id, int isActive)
        {
            var result = await _invRepo.ToggleStatusAsync(id, isActive);

            return Json(new
            {
                success = result,
                message = result ? "Status updated!" : "Failed to update."
            });
        }

        private async Task PopulateDropdownsAsync()
        {
            var dnList = await _dnRepo.GetAllDeliveryNoteAsync() ?? new List<tblDeliveryNoteHeader>();
            ViewBag.DeliveryNotes = dnList.Select(dn => new
            {
                dn.DNId,
                dn.CustomerId,
                dn.SOId,
                dn.ReferenceNo,
                LineItemsJson = System.Text.Json.JsonSerializer.Serialize(
                    (dn.DeliveryNoteItem ?? new List<tblDeliveryNoteItem>())
                        .Select(li => new { li.ProductId, li.Quantity })
                        .ToList()
                )
            }).ToList();

            // Filter Sales Orders with DeliveryNote status
            var DNList = (await _soRepo.GetAllSalesOrderAsync())
                .Where(po => po.IsActive == EStatus1.DeliveryNote)
                .ToList();
            ViewBag.SalesOrders = DNList;

            // Customers & Products
            ViewBag.Customers = await _customerRepo.GetAllCustomerAsync() ?? new List<tblCustomerMaster>();
            ViewBag.Products = await _productRepo.GetAllProductsAsync() ?? new List<tblProductMaster>();

            // --- POMap for line items ---
            var poMap = new Dictionary<int, object>();
            foreach (var po in DNList)
            {
                var dto = await _soRepo.GetSalesOrderByIdAsync(po.SOId);
                poMap[po.SOId] = new
                {
                    customerId = dto.CustomerId,
                    total = dto.Total,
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
