using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SolarTrading.Interfaces;
using SolarTrading.Models;
using System.Diagnostics;

namespace SolarTrading.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ICustomerRepo _customerRepo;
        private readonly IVendorRepo _vendorRepo;
        private readonly IProductRepo _productRepo;
        private readonly IPricelistRepo _pricelistRepo;
        private readonly IRequestForQuotationRepo _rfqRepo;
        private readonly IPurchaseOrderRepo _poRepo;
        private readonly IGoodsReceiptRepo _grRepo;
        private readonly IVendorBillRepo _vbRepo;
        private readonly IPaymentRepo _paymentRepo;

        public HomeController(ILogger<HomeController> logger, ICustomerRepo customerRepo, IVendorRepo vendorRepo, IProductRepo productRepo,
            IPricelistRepo pricelistRepo, IVendorBillRepo vbRepo, IRequestForQuotationRepo rfqRepo, IPurchaseOrderRepo poRepo, IGoodsReceiptRepo grRepo, IPaymentRepo paymentRepo)
        {
            _logger = logger;
            _customerRepo = customerRepo;
            _vendorRepo = vendorRepo;
            _productRepo = productRepo;
            _pricelistRepo = pricelistRepo;
            _rfqRepo = rfqRepo;
            _poRepo = poRepo;
            _grRepo = grRepo;
            _vbRepo = vbRepo;
            _paymentRepo = paymentRepo;
        }

        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> Dashboard()
        {
            ViewBag.CustomerCount = (await _customerRepo.GetAllCustomerAsync()).Count;
            ViewBag.VendorCount = (await _vendorRepo.GetAllVendorAsync()).Count;
            ViewBag.ProductCount = (await _productRepo.GetAllProductsAsync()).Count;
            ViewBag.PricelistCount = (await _pricelistRepo.GetAllPricelistsAsync()).Count;
            ViewBag.RFQCount = (await _rfqRepo.GetAllRequestForQuotationAsync()).Count;
            ViewBag.POCount = (await _poRepo.GetAllPurchaseOrderAsync()).Count;
            ViewBag.GRCount = (await _grRepo.GetAllGoodsReceiptAsync()).Count;
            ViewBag.VBCount = (await _vbRepo.GetAllVendorBillsAsync()).Count;
            ViewBag.PAYMENTCount = (await _paymentRepo.GetAllPaymentsAsync()).Count;

            return View();
        }


        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
