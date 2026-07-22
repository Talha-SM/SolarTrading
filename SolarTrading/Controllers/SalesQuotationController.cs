using Microsoft.AspNetCore.Mvc;
using SolarTrading.DTOs;
using SolarTrading.Helpers;
using SolarTrading.Interfaces;
using SolarTrading.Models;
using System.ComponentModel.DataAnnotations;

namespace SolarTrading.Controllers
{
    public class SalesQuotationController : Controller
    {
        private readonly ISalesQuotationRepo _sqRepo;
        private readonly ICustomerRepo _customerRepo;
        private readonly IProductRepo _productRepo;

        public SalesQuotationController(
            ISalesQuotationRepo sqRepo,
            ICustomerRepo customerRepo,
            IProductRepo productRepo)
        {
            _sqRepo = sqRepo;
            _customerRepo = customerRepo;
            _productRepo = productRepo;
        }

        public async Task<IActionResult> Index()
        {
            var sqs = await _sqRepo.GetAllSalesQuotationAsync();
            return View(sqs);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            ViewBag.ActiveStep = "SQ";   // ⭐ state highlight
            await PopulateDropdownsAsync();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(SalesQuotationHeaderDTO dto)
        {
            ViewBag.ActiveStep = "SQ";

            // 🔥 1️⃣ REMOVE default model binding errors ("The value '' is invalid.")
            foreach (var key in ModelState.Keys.ToList())
            {
                var errors = ModelState[key].Errors;
                if (errors.Any(e => e.ErrorMessage.Contains("The value")))
                {
                    errors.Clear();
                }
            }

            // 🔴 2️⃣ Validate LineItems existence
            if (dto.LineItems == null || !dto.LineItems.Any())
            {
                ModelState.AddModelError("", "At least one line item is required.");
            }
            else
            {
                // 🔴 3️⃣ Manual LineItem validation
                for (int i = 0; i < dto.LineItems.Count; i++)
                {
                    var li = dto.LineItems[i];

                    if (li.ProductId <= 0)
                        ModelState.AddModelError(
                            $"LineItems[{i}].ProductId",
                            "Product is required."
                        );

                    if (li.Quantity <= 0)
                        ModelState.AddModelError(
                            $"LineItems[{i}].Quantity",
                            "Quantity must be greater than zero."
                        );

                    if (li.UnitPrice <= 0)
                        ModelState.AddModelError(
                            $"LineItems[{i}].UnitPrice",
                            "Unit Price must be greater than zero."
                        );
                }
            }

            // ❌ 4️⃣ If validation fails
            if (!ModelState.IsValid)
            {
                ViewData["AlertType"] = "error";
                ViewData["AlertTitle"] = "Validation Error";
                ViewData["AlertMessage"] = "Please correct the highlighted Sales Quotation errors.";

                await PopulateDropdownsAsync();
                return View(dto);
            }

            // ✅ 5️⃣ Save SQ
            var result = await _sqRepo.AddSalesQuotationAsync(dto);
            if (!result)
            {
                ViewData["AlertType"] = "error";
                ViewData["AlertTit3w!le"] = "Save Failed";
                ViewData["AlertMessage"] = "Unable to save Sales Quotation.";

                await PopulateDropdownsAsync();
                return View(dto);
            }

            // 🔥 6️⃣ SET SQ = POSTED
            await _sqRepo.SetStatusAsync(dto.SQId, EStatus1.Posted);

            // 🔁 7️⃣ Redirect to SO
            return RedirectToAction("Create", "SalesOrder", new { sqId = dto.SQId });
        }


        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public async Task<IActionResult> Create(SalesQuotationHeaderDTO dto)
        //{
        //    ViewBag.ActiveStep = "SQ";

        //    if (dto.LineItems == null || !dto.LineItems.Any())
        //    {
        //        ModelState.AddModelError("", "At least one line item is required.");
        //    }

        //    for (int i = 0; i < dto.LineItems.Count; i++)
        //    {
        //        if (dto.LineItems[i].ProductId <= 0)
        //            ModelState.AddModelError($"LineItems[{i}].ProductId", "Product is required.");

        //        if (dto.LineItems[i].Quantity <= 0)
        //            ModelState.AddModelError($"LineItems[{i}].Quantity", "Quantity must be greater than zero.");

        //        if (dto.LineItems[i].UnitPrice <= 0)
        //            ModelState.AddModelError($"LineItems[{i}].UnitPrice", "Unit Price must be greater than zero.");
        //    }


        //    if (!ModelState.IsValid)
        //    {
        //        await PopulateDropdownsAsync();
        //        TempData["ErrorMessage"] = "Please correct the highlighted errors."; // Added generic message
        //        return View(dto);
        //    }


        //    var result = await _sqRepo.AddSalesQuotationAsync(dto);
        //    if (!result)
        //    {
        //        await PopulateDropdownsAsync();
        //        return View(dto);
        //    }

        //    // 🔥 SET RFQ = POSTED (CONFIRM)
        //    await _sqRepo.SetStatusAsync(dto.SQId, EStatus1.Posted);

        //    // 🔁 Redirect to PO
        //    return RedirectToAction("Create", "SalesOrder", new { sqId = dto.SQId });

        //}

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            await PopulateDropdownsAsync();

            var dto = await _sqRepo.GetSalesQuotationByIdAsync(id);
            if (dto == null)
                return RedirectToAction(nameof(Index));

            return View(dto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, SalesQuotationHeaderDTO dto)
        {
            if (!ModelState.IsValid)
            {
                await PopulateDropdownsAsync();
                LogModelStateErrors();
                return View(dto);
            }

            var result = await _sqRepo.UpdateSalesQuotationAsync(id, dto);

            if (!result.Success)
            {
                // If reason = Status Complete → special message
                if (result.Message.Contains("COMPLETE"))
                {
                    TempData["ErrorMessage"] = result.Message;
                    return RedirectToAction("Index");
                }

                // Validation failed
                ModelState.AddModelError("", result.Message);
                await PopulateDropdownsAsync();
                return View(dto);
            }

            return RedirectToAction(nameof(Index));
        }


        [HttpPost]
        public async Task<IActionResult> ToggleStatus(int id, bool isActive)
        {
            var result = await _sqRepo.ToggleStatusAsync(id, isActive);

            return Json(new
            {
                success = false,
                message = "Manual status change is not allowed for RFQs."
            });
        }

        private async Task PopulateDropdownsAsync()
        {
            // Only active Customers
            var allCustomers = await _customerRepo.GetAllCustomerAsync() ?? new List<tblCustomerMaster>();
            ViewBag.Customers = allCustomers.Where(v => v.IsActive == EStatus1.Active).ToList();

            // Only active products
            var allProducts = await _productRepo.GetAllProductsAsync() ?? new List<tblProductMaster>();
            ViewBag.Products = allProducts.Where(p => p.IsActive == EStatus1.Active && p.CanBePurchased == true && p.ProductType == "Product").ToList();
        }


        private void LogModelStateErrors()
        {
            var errors = ModelState.Values
                .SelectMany(v => v.Errors)
                .Select(e => e.ErrorMessage);

            if (errors.Any())
            {
                System.Diagnostics.Debug.WriteLine("Validation Errors: " + string.Join(" | ", errors));
            }
        }

        public static class DateValidator
        {
            public static ValidationResult ValidateFutureDate(DateTime date, ValidationContext context)
            {
                if (date.Date < DateTime.Today)
                {
                    return new ValidationResult("Order Deadline cannot be in the past.");
                }
                return ValidationResult.Success;
            }
        }

      

    }
}
