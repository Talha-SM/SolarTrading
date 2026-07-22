using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using SolarTrading.DTOs;
using SolarTrading.Helpers;
using SolarTrading.Interfaces;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace SolarTrading.Controllers
{
    public class PaymentController : Controller
    {
        private readonly IPaymentRepo _paymentRepo;
        private readonly IBankRepo _bankRepo;
        private readonly IVendorBillRepo _billRepo;
        private readonly IPurchaseOrderRepo _poRepo;
        private readonly IRequestForQuotationRepo _rfqRepo;

        public PaymentController(
            IPaymentRepo paymentRepo,
            IRequestForQuotationRepo rfqRepo,
            IPurchaseOrderRepo poRepo,
            IVendorBillRepo billRepo,
            IBankRepo bankRepo)
        {
            _paymentRepo = paymentRepo;
            _billRepo = billRepo;
            _bankRepo = bankRepo;
            _rfqRepo = rfqRepo;
            _poRepo = poRepo;
        }

        public async Task<IActionResult> Index()
        {
            var list = await _paymentRepo.GetAllPaymentsAsync();
            return View(list);
        }


        [HttpGet]
        public async Task<IActionResult> Create(int? vendorBillId)
        {
            var model = new PaymentDTO
            {
                Journal = "Bank"
            };

            // Lock Invoice if direct load
            ViewBag.LockInvoice = false;

            if (vendorBillId.HasValue)
            {
                var bill = await _billRepo.GetVendorBillByIdAsync(vendorBillId.Value);
                if (bill != null && bill.IsActive == EStatus1.UnPaid)
                {
                    model.InvoiceId = bill.BillId;
                    model.Amount = bill.Total;

                    // Lock the invoice select
                    ViewBag.LockInvoice = true;
                }
            }

            var invoices = (await _billRepo.GetAllVendorBillsAsync())
                .Where(x => x.IsActive == EStatus1.UnPaid)
                .ToList();

            ViewBag.Invoices = invoices.Select(x => new SelectListItem
            {
                Value = x.BillId.ToString(),
                Text = x.ReferenceNo,
                Selected = x.BillId == model.InvoiceId
            }).ToList();

            var banks = await _bankRepo.GetAllBanksAsync();
            ViewBag.Banks = banks.Where(b => b.BankType == "International").ToList();


            return View(model);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(PaymentDTO dto)
        {
            if (!ModelState.IsValid)
            {
                LogModelStateErrors();
                await PopulateDropdownsAsync();
                return View(dto);
            }

            var bill = await _billRepo.GetVendorBillByIdAsync(dto.InvoiceId);
            if (bill.IsActive != EStatus1.UnPaid)
            {
                ModelState.AddModelError("", "Invoice already paid.");
                return View(dto);
            }
            // 🔥 Update RFQ status to GoodReceipt
            if (bill != null && bill.BillId != 0)
            {
                await _billRepo.SetStatusAsync(bill.BillId, EStatus1.Paid);
            }

            if (bill != null && bill.POId != 0)
            {
                await _poRepo.SetStatusAsync(bill.POId, EStatus1.Paid);
            }

            var po = await _poRepo.GetPurchaseOrderByIdAsync(bill.POId);

            if (po.RFQId.HasValue)
            {
                await _rfqRepo.SetStatusAsync(po.RFQId.Value, EStatus1.Paid);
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

            await PopulateDropdownsAsync();

            return View(dto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, PaymentDTO dto)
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
            ViewBag.Invoices = await _billRepo.GetAllVendorBillsAsync();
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
            var bill = await _billRepo.GetVendorBillByIdAsync(invoiceId);

            if (bill == null || bill.IsActive != EStatus1.UnPaid)
                return Json(new { success = false });

            return Json(new
            {
                success = true,
                amount = bill.Total
            });
        }

    }
}
