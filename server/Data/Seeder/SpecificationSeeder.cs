using MongoDB.Driver;
using server.Data;
using server.Models;

namespace server.Data.Seeder
{
    /// <summary>
    /// Seed định nghĩa thông số kỹ thuật (Specification) theo từng danh mục.
    /// Chỉ seed định nghĩa (Name + CategoryId); Product giữ
    /// Specifications = [] — giá trị spec từng sản phẩm cập nhật sau.
    /// Gọi SAU CategorySeeder (tra Id theo NameCategory),
    /// TRƯỚC ProductSeeder.
    /// Chạy lại nhiều lần cũng an toàn (đã có cặp Name + CategoryId thì bỏ qua).
    /// </summary>
    public static class SpecificationSeeder
    {
        public static async Task SeedSpecificationsAsync(MongoDbContext context)
        {
            var specs = new[]
            {
                new { Category = "Điện thoại", Name = "Màn hình" },
                new { Category = "Điện thoại", Name = "Chip" },
                new { Category = "Điện thoại", Name = "RAM" },
                new { Category = "Điện thoại", Name = "Bộ nhớ trong" },
                new { Category = "Điện thoại", Name = "Camera chính" },
                new { Category = "Điện thoại", Name = "Pin" },

                new { Category = "Laptop", Name = "CPU" },
                new { Category = "Laptop", Name = "RAM" },
                new { Category = "Laptop", Name = "Ổ cứng" },
                new { Category = "Laptop", Name = "Màn hình" },
                new { Category = "Laptop", Name = "Card đồ họa" },
                new { Category = "Laptop", Name = "Pin" },

                new { Category = "Máy tính bảng", Name = "Màn hình" },
                new { Category = "Máy tính bảng", Name = "Chip" },
                new { Category = "Máy tính bảng", Name = "RAM" },
                new { Category = "Máy tính bảng", Name = "Bộ nhớ trong" },
                new { Category = "Máy tính bảng", Name = "Pin" },

                new { Category = "Tai nghe", Name = "Driver" },
                new { Category = "Tai nghe", Name = "Chống ồn" },
                new { Category = "Tai nghe", Name = "Bluetooth" },
                new { Category = "Tai nghe", Name = "Pin" },
                new { Category = "Tai nghe", Name = "Trọng lượng" },

                new { Category = "Đồng hồ thông minh", Name = "Màn hình" },
                new { Category = "Đồng hồ thông minh", Name = "Pin" },
                new { Category = "Đồng hồ thông minh", Name = "Cảm biến sức khỏe" },
                new { Category = "Đồng hồ thông minh", Name = "Chống nước" },
                new { Category = "Đồng hồ thông minh", Name = "Tương thích" },

                new { Category = "Máy ảnh", Name = "Cảm biến" },
                new { Category = "Máy ảnh", Name = "Độ phân giải" },
                new { Category = "Máy ảnh", Name = "Quay video" },
                new { Category = "Máy ảnh", Name = "Lấy nét" },
                new { Category = "Máy ảnh", Name = "Trọng lượng" },

                new { Category = "Loa", Name = "Công suất" },
                new { Category = "Loa", Name = "Pin" },
                new { Category = "Loa", Name = "Chống nước" },
                new { Category = "Loa", Name = "Bluetooth" },

                new { Category = "Phụ kiện", Name = "Kết nối" },
                new { Category = "Phụ kiện", Name = "Tương thích" },
                new { Category = "Phụ kiện", Name = "Chất liệu" },
                new { Category = "Phụ kiện", Name = "Bảo hành" },
            };

            var categories = await context.Categories
                .Find(_ => true)
                .ToListAsync();
            var categoryIdByName = categories
                .ToDictionary(c => c.NameCategory, c => c.Id);

            foreach (var s in specs)
            {
                if (!categoryIdByName.TryGetValue(s.Category, out var categoryId))
                    throw new InvalidOperationException(
                        $"Chưa seed danh mục '{s.Category}'. Chạy CategorySeeder trước.");

                var exists = await context.Specifications
                    .Find(x => x.Name == s.Name && x.CategoryId == categoryId)
                    .AnyAsync();
                if (exists)
                    continue;

                await context.Specifications.InsertOneAsync(new Specification
                {
                    // Không set Id — BaseModels tự sinh UUID v7.
                    Name = s.Name,
                    CategoryId = categoryId,
                });
            }
        }
    }
}