using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using SolarTrading.DTOs;
using SolarTrading.Helpers;
using SolarTrading.Interfaces;

namespace SolarTrading.Controllers
{
    public class OutgoingPaymentController : Controller
    {
        private readonly IOutgoingPaymentRepo _paymentRepo;
        private readonly IBankRepo _bankRepo;
        private readonly IInvoiceRepo _invRepo;
        private readonly ISalesOrderRepo _soRepo;
        private readonly ISalesQuotationRepo _sqRepo;

        public OutgoingPaymentController(
            IOutgoingPaymentRepo paymentRepo,
            ISalesQuotationRepo sqRepo,
            ISalesOrderRepo soRepo,
            IInvoiceRepo invRepo,
            IBankRepo bankRepo)
        {
            _paymentRepo = paymentRepo;
            _invRepo = invRepo;
            _bankRepo = bankRepo;
            _sqRepo = sqRepo;
            _soRepo = soRepo;
        }
     
        public async Task<IActionResult> Index()
        {
            var list = await _paymentRepo.GetAllPaymentsAsync();
            return View(list);
        }


        [HttpGet]
        public async Task<IActionResult> Create(int? invoiceId)

        {
            var model = new OutgoingPaymentDTO
            {
                //PaymentDate = DateTime.Today,
                Journal = "Bank"
            };

            if (invoiceId.HasValue)
            {
                var inv = await _invRepo.GetInvoiceByIdAsync(invoiceId.Value);
                if (inv != null && inv.IsActive == EStatus1.UnPaid)
                {
                    model.InvId = inv.InvId;
                    model.Amount = inv.Total;

                    ViewBag.LockInvoice = true;
                }
            }

            var invoices = (await _invRepo.GetAllInvoicesAsync())
                .Where(x => x.IsActive == EStatus1.UnPaid)
                .ToList();

            ViewBag.Invoices = invoices.Select(x => new SelectListItem
            {
                Value = x.InvId.ToString(),
                Text = x.ReferenceNo,
                Selected = x.InvId == model.InvId
            }).ToList();


            var banks = await _bankRepo.GetAllBanksAsync();
            ViewBag.Banks = banks.Where(b => b.BankType == "Local").ToList();

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(OutgoingPaymentDTO dto)
        {
            if (!ModelState.IsValid)
            {
                LogModelStateErrors();
                await PopulateDropdownsAsync();
                return View(dto);
            }

            var inv = await _invRepo.GetInvoiceByIdAsync(dto.InvId);
            if (inv.IsActive != EStatus1.UnPaid)
            {
                ModelState.AddModelError("", "Invoice already paid.");
                return View(dto);
            }
            // 🔥 Update RFQ status to GoodReceipt
            if (inv != null && inv.InvId != 0)
            {
                await _invRepo.SetStatusAsync(inv.InvId, EStatus1.Paid);
            }

            if (inv != null && inv.SOId != 0)
            {
                await _soRepo.SetStatusAsync(inv.SOId, EStatus1.Paid);
            }

            var so = await _soRepo.GetSalesOrderByIdAsync(inv.SOId);

            if (so.SQId.HasValue)
            {
                await _sqRepo.SetStatusAsync(so.SQId.Value, EStatus1.Paid);
            }

            var result = await _paymentRepo.AddPaymentAsync(dto);

            if (!result)
            {
                ModelState.AddModelError("", "Failed to create Payment.");
                await PopulateDropdownsAsync();
                return View(dto);
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            await PopulateDropdownsAsync();

            var dto = await _paymentRepo.GetPaymentByIdAsync(id);
            if (dto == null)
                return RedirectToAction(nameof(Index));

            // 🔥 Editable only if payment is UnPaid
            dto.IsEditable = dto.IsActive == (int)EStatus1.UnPaid;

            return View(dto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, OutgoingPaymentDTO dto)
        {
            if (!ModelState.IsValid)
            {
                LogModelStateErrors();
                await PopulateDropdownsAsync();
                return View(dto);
            }

            var updated = await _paymentRepo.UpdatePaymentAsync(id, dto);

            if (!updated.Success)
            {
                ModelState.AddModelError("", "Failed to update Payment.");
                await PopulateDropdownsAsync();
                return View(dto);
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> ToggleStatus(int id, int isActive)
        {
            var result = await _paymentRepo.ToggleStatusAsync(id, isActive);

            return Json(new
            {
                success = result,
                message = result ? "Status updated successfully!" : "Failed to update status."
            });
        }

        private async Task PopulateDropdownsAsync()
        {
            ViewBag.Banks = await _bankRepo.GetAllBanksAsync();
            ViewBag.Invoices = await _invRepo.GetAllInvoicesAsync();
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
                    "Payment Validation Errors: " + string.Join(" | ", errors)
                );
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetInvoiceAmount(int invoiceId)
        {
            var inv = await _invRepo.GetInvoiceByIdAsync(invoiceId);

            if (inv == null || inv.IsActive != EStatus1.UnPaid)
                return Json(new { success = false });

            return Json(new
            {
                success = true,
                amount = inv.Total
            });
        }

    }
}
