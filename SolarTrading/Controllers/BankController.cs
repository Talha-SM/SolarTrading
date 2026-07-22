using Microsoft.AspNetCore.Mvc;
using SolarTrading.DTOs;
using SolarTrading.Interfaces;
using SolarTrading.Models;
using SolarTrading.Helpers;

namespace SolarTrading.Controllers
{
    public class BankController : Controller
    {
        private readonly IBankRepo _bankRepo;

        public BankController(IBankRepo bankRepo)
        {
            _bankRepo = bankRepo;
        }

        public async Task<IActionResult> Index()
        {
            var banks = await _bankRepo.GetAllBanksAsync();
            return View(banks);
        }

    }
}
