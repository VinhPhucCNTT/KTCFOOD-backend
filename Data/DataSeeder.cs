namespace Backend.Data;

using Backend.Entities;

public static class DataSeeder
{
    public static async Task SeedAsync(AppDbContext context)
    {
        await SeedProducts(context);

        await context.SaveChangesAsync();
    }

    private static async Task SeedProducts(AppDbContext context)
    {
        if (context.Products.Any()) return;

        var products = new List<Product>
        {
            new() {
                Id = 1,
                ProductCode = "KTC-TUNA-170",
                ProductName = "Cá ngừ đóng hộp 170g",
                Unit = "Lon",
                StandardPrice = 32000,
                PreservationDurationInDays = 1095, // 3 năm
                CreatedAt = DateTime.UtcNow
            },
            new() {
                Id = 2,
                ProductCode = "KTC-SARDINE-155",
                ProductName = "Cá mòi sốt cà 155g",
                Unit = "Lon",
                StandardPrice = 25000,
                PreservationDurationInDays = 1095,
                CreatedAt = DateTime.UtcNow
            },
            new() {
                Id = 3,
                ProductCode = "KTC-SHRIMP-200",
                ProductName = "Tôm sốt bơ tỏi 200g",
                Unit = "Lon",
                StandardPrice = 42000,
                PreservationDurationInDays = 730,
                CreatedAt = DateTime.UtcNow
            },
            new() {
                Id = 4,
                ProductCode = "KTC-MACKEREL-180",
                ProductName = "Cá thu sốt cà 180g",
                Unit = "Lon",
                StandardPrice = 35000,
                PreservationDurationInDays = 1095,
                CreatedAt = DateTime.UtcNow
            }
        };

        await context.Products.AddRangeAsync(products);
    }

    private static async Task SeedPackagingMaterials(AppDbContext context)
    {
        if (context.PackagingMaterials.Any()) return;

        var packagingMaterials = new List<PackagingMaterial>
        {
            new PackagingMaterial
            {
                Id = 1,
                PackageName = "Lon thiếc 170g",
                Unit = "Cái"
            },
            new PackagingMaterial
            {
                Id = 2,
                PackageName = "Lon thiếc 200g",
                Unit = "Cái"
            },
            new PackagingMaterial
            {
                Id = 3,
                PackageName = "Nắp lon Easy Open",
                Unit = "Cái"
            },
            new PackagingMaterial
            {
                Id = 4,
                PackageName = "Thùng carton 24 lon",
                Unit = "Thùng"
            },
            new PackagingMaterial
            {
                Id = 5,
                PackageName = "Nhãn dán sản phẩm",
                Unit = "Cái"
            }
        };

        await context.PackagingMaterials.AddRangeAsync(packagingMaterials);
    }
    private static async Task SeedMaterials(AppDbContext context)
    {
        if (context.Materials.Any()) return;

        var materials = new List<Material>
        {
            new Material
            {
                Id = 1,
                Name = "Cá ngừ đông lạnh",
                Unit = "Kg",
                Type = "Seafood",
                Note = "Nguyên liệu chính"
            },
            new Material
            {
                Id = 2,
                Name = "Cá mòi tươi",
                Unit = "Kg",
                Type = "Seafood",
                Note = ""
            },
            new Material
            {
                Id = 3,
                Name = "Tôm đông lạnh",
                Unit = "Kg",
                Type = "Seafood",
                Note = ""
            },
            new Material
            {
                Id = 4,
                Name = "Sốt cà chua",
                Unit = "Kg",
                Type = "Sauce",
                Note = ""
            },
            new Material
            {
                Id = 5,
                Name = "Dầu thực vật",
                Unit = "Lít",
                Type = "Ingredient",
                Note = ""
            },
            new Material
            {
                Id = 6,
                Name = "Muối tinh",
                Unit = "Kg",
                Type = "Seasoning",
                Note = ""
            },
            new Material
            {
                Id = 7,
                Name = "Đường",
                Unit = "Kg",
                Type = "Seasoning",
                Note = ""
            },
            new Material
            {
                Id = 8,
                Name = "Tỏi băm",
                Unit = "Kg",
                Type = "Seasoning",
                Note = "Dùng cho sản phẩm tôm"
            }
        };

        await context.Materials.AddRangeAsync(materials);
    }

    // private static async Task Seed_xx_s(AppDbContext context)
    // {
    //     if (context._xx_s.Any()) return;

    //     await context._xx_s.AddRangeAsync(_xx_);
    // }
}