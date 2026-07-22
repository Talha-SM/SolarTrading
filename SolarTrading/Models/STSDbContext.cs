using Microsoft.EntityFrameworkCore;

namespace SolarTrading.Models
{
    public class STSDbContext : DbContext
    {
        public STSDbContext() { }
        public STSDbContext(DbContextOptions<STSDbContext> options)
            : base(options)
        {
        }

        public DbSet<tblCustomerMaster> CustomerMaster { get; set; }
        public DbSet<tblVendorMaster> VendorMaster { get; set; }
        public DbSet<tblProductMaster> ProductMaster { get; set; }
        public DbSet<tblPricelistMaster> PricelistMaster { get; set; }
        public DbSet<tblWarehouseMaster> WarehouseMaster { get; set; }
        public DbSet<tblLandedCostHeader> LandedCostHeader { get; set; }
        public DbSet<tblLandedCostItem> LandedCostItem { get; set; }
        public DbSet<tblPayment> Payment { get; set; }
        public DbSet<tblOutgoingPayment> OutgoingPayment { get; set; }
        public DbSet<tblInventory> Inventory { get; set; }
        public DbSet<tblBank> Bank { get; set; }
        public DbSet<tblRequestForQuotationHeader> RequestForQuotationHeader { get; set; }
        public DbSet<tblRequestForQuotationItem> RequestForQuotationItem { get; set; }
        public DbSet<tblPurchaseOrderHeader> PurchaseOrderHeader { get; set; }
        public DbSet<tblPurchaseOrderItem> PurchaseOrderItem { get; set; }
        public DbSet<tblGoodsReceiptHeader> GoodsReceiptHeader { get; set; }
        public DbSet<tblGoodsReceiptItem> GoodsReceiptItem { get; set; }
        public DbSet<tblVendorBillHeader> VendorBillHeader { get; set; }
        public DbSet<tblVendorBillItem> VendorBillItem { get; set; }

        public DbSet<tblSalesQuotationHeader> SalesQuotationHeader { get; set; }
        public DbSet<tblSalesQuotationItem> SalesQuotationItem { get; set; }

        public DbSet<tblSalesOrderHeader> SalesOrderHeader { get; set; }
        public DbSet<tblSalesOrderItem> SalesOrderItem { get; set; }

        public DbSet<tblDeliveryNoteHeader> DeliveryNoteHeader { get; set; }
        public DbSet<tblDeliveryNoteItem> DeliveryNoteItem { get; set; }
        public DbSet<tblInvoiceHeader> InvoiceHeader { get; set; }
        public DbSet<tblInvoiceItem> InvoiceItem { get; set; }
        public DbSet<tblUser> tblUser { get; set; }

    }
}
