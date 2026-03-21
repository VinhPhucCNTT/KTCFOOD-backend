using Backend.Entities;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Internal;

namespace Backend.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<User> Users { get; set; }
    public DbSet<Product> Products { get; set; }
    public DbSet<ProductionBatch> ProductionBatches { get; set; }
    public DbSet<BOM> BOMs { get; set; }
    public DbSet<Customer> Customers { get; set; }
    public DbSet<FinishedGoodsExport> FinishedGoodsExports { get; set; }
    public DbSet<FinishedGoodsInventory> FinishedGoodsInventories { get; set; }
    public DbSet<Material> Materials { get; set; }
    public DbSet<Supplier> Suppliers { get; set; }
    public DbSet<MaterialExport> MaterialExports { get; set; }
    public DbSet<MaterialImport> MaterialImports { get; set; }
    public DbSet<PackagingExport> PackagingExports { get; set; }
    public DbSet<PackagingImport> PackagingImports { get; set; }
    public DbSet<PackagingMaterial> PackagingMaterials { get; set; }
    public DbSet<ProductionLabor> ProductionLabors { get; set; }
    public DbSet<SalesOrder> SalesOrders { get; set; }
    public DbSet<SalesOrderDetail> SalesOrderDetails { get; set; }
    public DbSet<Shipment> Shipments { get; set; }
}