using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SolarTrading.DTOs;
using SolarTrading.Interfaces;
using SolarTrading.Models;
using System;

namespace SolarTrading.Controllers
{
    public class CustomerMasterController : Controller
    {
        private readonly ICustomerRepo _customerRepo;
        private readonly STSDbContext _context;

        public CustomerMasterController(STSDbContext context, ICustomerRepo customerRepo)
        {
            _context = context;
            _customerRepo = customerRepo;
        }

        private async Task<bool> CNICExistsAsync(string cnic)
        {
            return await _context.CustomerMaster
                .AnyAsync(x => x.CNIC == cnic);
        }


        public async Task<IActionResult> Index()
        {
            var customers = await _customerRepo.GetAllCustomerAsync();
            return View(customers);
        }

        [HttpGet]
        public IActionResult Create() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CustomerMasterDTO dto)
        {
            // 🔹 Duplicate CNIC check
            if (await CNICExistsAsync(dto.CNIC))
            {
                ModelState.AddModelError("CNIC", "This CNIC already exists.");
            }

            if (!ModelState.IsValid)
            {
                var errors = ModelState
                    .Where(x => x.Value.Errors.Count > 0)
                    .Select(x => $"{x.Key}: {string.Join(", ", x.Value.Errors.Select(e => e.ErrorMessage))}");

                System.Diagnostics.Debug.WriteLine("Validation errors:\n" + string.Join("\n", errors));
                return View(dto);
            }

            var success = await _customerRepo.AddCustomerAsync(dto);
            if (!success)
            {
                ModelState.AddModelError("", "Failed to save customer record.");
                return View(dto);
            }

            return RedirectToAction(nameof(Index));
        }



        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var customer = await _customerRepo.GetCustomerByIdAsync(id);
            if (customer == null)
                return RedirectToAction(nameof(Index));

            return View(customer);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, CustomerMasterDTO dto)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage);
                System.Diagnostics.Debug.WriteLine("Validation Errors: " + string.Join(" | ", errors));
                return View(dto);
            }

            var updated = await _customerRepo.UpdateCustomerAsync(id, dto);

            if (!updated)
            {
                ModelState.AddModelError("", "Unable to update record (database error).");
                System.Diagnostics.Debug.WriteLine("Repository update returned false for id: " + id);
                return View(dto);
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> ToggleStatus(int id, bool isActive)
        {
            var result = await _customerRepo.ToggleStatusAsync(id, isActive);

            if (result)
                return Json(new { success = true, message = "Status updated successfully!" });
            else
                return Json(new { success = false, message = "Failed to update status." });
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _customerRepo.DeleteCustomerAsync(id);

            if (!result)
                return Json(new { success = false, message = "Customer not found." });

            return Json(new { success = true });
        }


    }
}
