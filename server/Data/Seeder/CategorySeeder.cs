using MongoDB.Driver;
using server.Data;
using server.Models;

namespace server.Data.Seeder
{
    /// <summary>
    /// Seed 8 danh mục demo, đều là danh mục gốc (ParentId = null).
    /// Gọi SAU UserSeeder và TRƯỚC ProductSeeder / PostSeeder
    /// (2 file đó tra Id theo NameCategory).
    /// Chạy lại nhiều lần cũng an toàn (đã có NameCategory thì bỏ qua).
    /// </summary>
    public static class CategorySeeder
    {
        public static async Task SeedCategoriesAsync(MongoDbContext context)
        {
            var names = new[]
            {
                "Điện thoại",
                "Laptop",
                "Máy tính bảng",
                "Tai nghe",
                "Đồng hồ thông minh",
                "Máy ảnh",
                "Loa",
                "Phụ kiện",
            };

            foreach (var name in names)
            {
                var exists = await context.Categories
                    .Find(c => c.NameCategory == name)
                    .AnyAsync();
                if (exists)
                    continue;

                await context.Categories.InsertOneAsync(new Category
                {
                    // Không set Id — BaseModels tự sinh UUID v7.
                    NameCategory = name,
                    ParentId = null,
                    IsActive = true,
                });
            }
        }
    }
}