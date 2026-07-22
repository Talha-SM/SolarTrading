using Microsoft.AspNetCore.Mvc;
using SolarTrading.DTOs;
using SolarTrading.Helpers;
using SolarTrading.Interfaces;
using SolarTrading.Models;
using System.ComponentModel.DataAnnotations;

namespace SolarTrading.Controllers
{
    public class RequestForQuotationController : Controller
    {
        private readonly IRequestForQuotationRepo _rfqRepo;
        private readonly IVendorRepo _vendorRepo;
        private readonly IProductRepo _productRepo;

        public RequestForQuotationController(
            IRequestForQuotationRepo rfqRepo,
            IVendorRepo vendorRepo,
            IProductRepo productRepo)
        {
            _rfqRepo = rfqRepo;
            _vendorRepo = vendorRepo;
            _productRepo = productRepo;
        }

        public async Task<IActionResult> Index()
        {
            var rfqs = await _rfqRepo.GetAllRequestForQuotationAsync();
            return View(rfqs);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            ViewBag.ActiveStep = "RFQ";   // ⭐ state highlight
            await PopulateDropdownsAsync();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(RequestForQuotationHeaderDTO dto)
        {
            ViewBag.ActiveStep = "RFQ";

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

            try
            {
                var result = await _rfqRepo.AddRequestForQuotationAsync(dto);
                if (!result)
                    throw new Exception("Failed to create RFQ.");
            }
            catch (Exception ex)
            {
                await PopulateDropdownsAsync();

                ViewData["AlertType"] = "error";
                ViewData["AlertTitle"] = "RFQ Error";
                ViewData["AlertMessage"] = ex.Message;

                return View(dto);
            }

            // 🔥 Set status = POSTED
            await _rfqRepo.SetStatusAsync(dto.RFQId, EStatus1.Posted);

            return RedirectToAction("Create", "PurchaseOrder", new { rfqId = dto.RFQId });
        }



        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public async Task<IActionResult> Create(RequestForQuotationHeaderDTO dto)
        //{
        //    ViewBag.ActiveStep = "RFQ";

        //    // ❌ REMOVE manual validation loops
        //    // DTO + IValidatableObject already handle this

        //    if (!ModelState.IsValid)
        //    {
        //        await PopulateDropdownsAsync();

        //        // 🔥 COLLECT ALL MODEL ERRORS (including LineItems)
        //        var errors = ModelState
        //            .Where(x => x.Value.Errors.Count > 0)
        //            .SelectMany(x => x.Value.Errors)
        //            .Select(x => x.ErrorMessage)
        //            .ToList();

        //        ViewData["AlertType"] = "error";
        //        ViewData["AlertTitle"] = "Validation Error";
        //        ViewData["AlertMessage"] = string.Join("\n", errors);

        //        return View(dto);
        //    }

        //    try
        //    {
        //        var result = await _rfqRepo.AddRequestForQuotationAsync(dto);
        //        if (!result)
        //            throw new Exception("Failed to create RFQ.");
        //    }
        //    catch (Exception ex)
        //    {
        //        await PopulateDropdownsAsync();

        //        ViewData["AlertType"] = "error";
        //        ViewData["AlertTitle"] = "RFQ Error";
        //        ViewData["AlertMessage"] = ex.Message;

        //        return View(dto);
        //    }

        //    // 🔥 SET RFQ = POSTED
        //    await _rfqRepo.SetStatusAsync(dto.RFQId, EStatus1.Posted);

        //    return RedirectToAction("Create", "PurchaseOrder", new { rfqId = dto.RFQId });
        //}


        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            await PopulateDropdownsAsync();

            var dto = await _rfqRepo.GetRequestForQuotationByIdAsync(id);
            if (dto == null)
                return RedirectToAction(nameof(Index));

            return View(dto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, RequestForQuotationHeaderDTO dto)
        {
            if (!ModelState.IsValid)
            {
                await PopulateDropdownsAsync();
                LogModelStateErrors();
                return View(dto);
            }

            var result = await _rfqRepo.UpdateRequestForQuotationAsync(id, dto);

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
            var result = await _rfqRepo.ToggleStatusAsync(id, isActive);

            return Json(new
            {
                success = false,
                message = "Manual status change is not allowed for RFQs."
            });
        }

        private async Task PopulateDropdownsAsync()
        {
            // Only active vendors
            var allVendors = await _vendorRepo.GetAllVendorAsync() ?? new List<tblVendorMaster>();
            ViewBag.Vendors = allVendors.Where(v => v.IsActive == EStatus1.Active).ToList();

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

        [HttpGet]
        public async Task<IActionResult> GetPrice(int vendorId, int productId)
        {
            var price = await _rfqRepo.GetPriceAsync(vendorId, productId);
            var product = await _productRepo.GetProductByIdAsync(productId);
            //if (price == null)
            //    return Json(new { found = false });
            //if (product == null)
            //{
            //    return Json(new { found = false });
            //}

            return Json(new
            {
                found = true,
                unitPrice = price?.UnitPrice ?? product.SalePrice,
                quantity = price?.Quantity
            });
        }

    }
}
