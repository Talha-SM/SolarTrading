using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SolarTrading.DTOs;
using SolarTrading.Interfaces;
using SolarTrading.Models;
using SolarTrading.Repositories;

namespace SolarTrading.Controllers
{
    public class VendorMasterController : Controller
    {
        private readonly IVendorRepo _vendorRepo;
        private readonly STSDbContext _context;

        public VendorMasterController(STSDbContext context, IVendorRepo vendorRepo)
        {
            _context = context;
            _vendorRepo = vendorRepo;
        }

        private async Task<bool> CNICExistsAsync(string cnic)
        {
            return await _context.VendorMaster
                .AnyAsync(x => x.CNIC == cnic);
        }

        public async Task<IActionResult> Index()
        {
            var vendors = await _vendorRepo.GetAllVendorAsync();
            return View(vendors);
        }

        [HttpGet]
        public IActionResult Create() => View();

        [HttpPost]
        public async Task<IActionResult> Create(VendorMasterDTO dto)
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


            var success = await _vendorRepo.AddVendorAsync(dto);
            if (!success)
            {
                ModelState.AddModelError("", "Failed to save vendor record.");
                return View(dto);
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var vendor = await _vendorRepo.GetVendorByIdAsync(id);
            if (vendor == null)
                return RedirectToAction(nameof(Index));

            return View(vendor);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, VendorMasterDTO dto)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage);
                System.Diagnostics.Debug.WriteLine("Validation Errors: " + string.Join(" | ", errors));
                return View(dto);
            }

            var updated = await _vendorRepo.UpdateVendorAsync(id, dto);

            if (!updated)
            {
                ModelState.AddModelError("", "Unable to update vendor record (database error).");
                System.Diagnostics.Debug.WriteLine($"Repository update failed for VendorId: {id}");
                return View(dto);
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> ToggleStatus(int id, bool isActive)
        {
            var result = await _vendorRepo.ToggleStatusAsync(id, isActive);

            if (result)
                return Json(new { success = true, message = "Status updated successfully!" });
            else
                return Json(new { success = false, message = "Failed to update status." });
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _vendorRepo.DeleteVendorAsync(id);

            if (!result)
                return Json(new { success = false, message = "Vendor not found." });

            return Json(new { success = true });
        }
    }
}
