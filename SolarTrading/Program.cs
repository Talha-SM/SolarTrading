using Microsoft.EntityFrameworkCore;
using SolarTrading.Interfaces;
using SolarTrading.Models;
using SolarTrading.Repositories;
using SolarTrading.Repository;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

var provider = builder.Services.BuildServiceProvider();
var config = provider.GetRequiredService<IConfiguration>();
builder.Services.AddDbContext<STSDbContext>(item => item.UseSqlServer(config.GetConnectionString("DefaultConnection")));

builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

builder.Services.AddScoped<ICustomerRepo, CustomerRepo>();
builder.Services.AddScoped<IVendorRepo, VendorRepo>();
builder.Services.AddScoped<IProductRepo, ProductRepo>();
builder.Services.AddScoped<IPricelistRepo, PricelistRepo>();
builder.Services.AddScoped<IRequestForQuotationRepo, RequestForQuotationRepo>();
builder.Services.AddScoped<IPurchaseOrderRepo, PurchaseOrderRepo>();
builder.Services.AddScoped<IGoodsReceiptRepo, GoodsReceiptRepo>();
builder.Services.AddScoped<IWarehouseRepo, WarehouseRepo>();
builder.Services.AddScoped<IVendorBillRepo, VendorBillRepo>();
builder.Services.AddScoped<ILandedCostRepo, LandedCostRepo>();
builder.Services.AddScoped<IPaymentRepo, PaymentRepo>();
builder.Services.AddScoped<IBankRepo, BankRepo>();
builder.Services.AddScoped<ISalesQuotationRepo, SalesQuotationRepo>();
builder.Services.AddScoped<ISalesOrderRepo, SalesOrderRepo>();
builder.Services.AddScoped<IDeliveryNoteRepo, DeliveryNoteRepo>();
builder.Services.AddScoped<IInvoiceRepo, InvoiceRepo>();
builder.Services.AddScoped<IOutgoingPaymentRepo, OutgoingPaymentRepo>();
builder.Services.AddScoped<IAuthRepo, AuthRepo>();


var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();
app.UseSession();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
