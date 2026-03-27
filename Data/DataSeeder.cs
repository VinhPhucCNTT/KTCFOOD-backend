namespace Backend.Data;

using Backend.Entities;

// NOTE: NOT COMPLETED
public static class DataSeeder
{
    public static async Task SeedAsync(AppDbContext context)
    {
        await SeedProducts(context);
    }

    private static async Task SeedProducts(AppDbContext context)
    {
        if (context.Products.Any()) return;

        var products = new List<Product>
        {
            new() {ProductName="Nước ngọt", ProductCode="CAN-001", Unit="lon", StandardPrice=10000},
            new() {ProductName="Nước tương", ProductCode="BOT-001", Unit="chai", StandardPrice=50000},
            new() {ProductName="Cá hồi đóng lon", ProductCode="CAN-002", Unit="lon", StandardPrice=25000},
            new() {ProductName="Snack bánh phồng tôm", ProductCode="BAG-001", Unit="bọc", StandardPrice=5000}
        };

        await context.Products.AddRangeAsync(products);
    }
}