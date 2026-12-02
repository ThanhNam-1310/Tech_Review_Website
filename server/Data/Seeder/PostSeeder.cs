using System.Globalization;
using System.Text;
using MongoDB.Driver;
using server.Common.Enums;
using server.Data;
using server.Models;

namespace server.Data.Seeder
{
    /// <summary>
    /// Seed 14 bài viết demo, mỗi bài gắn đúng CategoryId + ProductId
    /// đã seed và có Rating (lượt xem / thích / bình luận).
    /// PublicDate rải từ 1 tới 40 ngày trước để các section trang chủ
    /// lọc theo ngày (?days=7, ?days=30) hiện ra khác nhau.
    /// Gọi SAU UserSeeder + CategorySeeder + ProductSeeder.
    /// Không seed ảnh: ThumbnailUrl = "", Contents = [].
    /// Chạy lại nhiều lần cũng an toàn (đã có Title thì bỏ qua).
    /// </summary>
    public static class PostSeeder
    {
        public static async Task SeedPostsAsync(MongoDbContext context)
        {
            var posts = new[]
            {
                new { Title = "Đánh giá iPhone 16 Pro Max sau 1 tháng sử dụng",
                      Author = "chuyengia.minh", Category = "Điện thoại",
                      Product = "iPhone 16 Pro Max", DaysAgo = 1,
                      IsHightLight = true, IsEditorPick = true,
                      Views = 12480, Likes = 842, Comments = 96,
                      Description = "Sau 1 tháng dùng làm máy chính, iPhone 16 Pro Max cho thấy sự cân bằng hiếm có trong tầm giá: camera 48MP chụp đêm tốt, pin dùng cả ngày, nhưng máy vẫn nặng tay khi dùng lâu." },
                new { Title = "MacBook Air M4: pin cả ngày có đúng như quảng cáo?",
                      Author = "chuyengia.linh", Category = "Laptop",
                      Product = "MacBook Air M4", DaysAgo = 3,
                      IsHightLight = true, IsEditorPick = false,
                      Views = 9820, Likes = 631, Comments = 54,
                      Description = "Một bên là hiệu năng trên watt và pin cả ngày, một bên là khả năng tương thích phần mềm; bài này đo pin thật của MacBook Air M4 trong một tuần làm việc văn phòng." },
                new { Title = "Dell XPS 13: mỏng nhẹ nhưng có yếu?",
                      Author = "chuyengia.linh", Category = "Laptop",
                      Product = "Dell XPS 13", DaysAgo = 5,
                      IsHightLight = false, IsEditorPick = true,
                      Views = 7310, Likes = 418, Comments = 37,
                      Description = "Dell XPS 13 nhẹ chưa tới 1,2kg nhưng vẫn chạy tốt các tác vụ văn phòng và đồ họa nhẹ, đánh đổi bằng cổng kết nối ít và khả năng nâng cấp gần như bằng không." },
                new { Title = "Sony WH-1000XM6 và cuộc đua chống ồn chủ động",
                      Author = "chuyengia.minh", Category = "Tai nghe",
                      Product = "Sony WH-1000XM6", DaysAgo = 8,
                      IsHightLight = false, IsEditorPick = false,
                      Views = 6540, Likes = 502, Comments = 41,
                      Description = "Thế hệ mới cải thiện chống ồn ở dải tần thấp và chất âm cân bằng hơn, nhưng mức giá cao khiến nó phải đối đầu trực tiếp với những đối thủ rẻ hơn mà không kém nhiều." },
                new { Title = "Galaxy S25 Ultra có đáng lên đời từ S24?",
                      Author = "nguyenvana", Category = "Điện thoại",
                      Product = "Samsung Galaxy S25 Ultra", DaysAgo = 12,
                      IsHightLight = false, IsEditorPick = false,
                      Views = 5890, Likes = 376, Comments = 63,
                      Description = "Galaxy AI, camera zoom 100x và bút S Pen là những điểm mới lớn nhất; còn lại S25 Ultra giống S24 tới mức nhiều người dùng cũ sẽ chần chừ khi lên đời." },
                new { Title = "Xiaomi 15T Pro và bài toán hiệu năng trên giá thành",
                      Author = "tranthib", Category = "Điện thoại",
                      Product = "Xiaomi 15T Pro", DaysAgo = 15,
                      IsHightLight = false, IsEditorPick = false,
                      Views = 4210, Likes = 289, Comments = 28,
                      Description = "Chip flagship, sạc siêu nhanh và camera Leica trong một thân máy tầm trung: Xiaomi tiếp tục chơi bài giá trị, nhưng phần mềm và chính sách cập nhật có theo kịp?" },
                new { Title = "iPad Air M3 cho sinh viên: đủ dùng hay nên lên Pro?",
                      Author = "chuyengia.linh", Category = "Máy tính bảng",
                      Product = "iPad Air M3", DaysAgo = 20,
                      IsHightLight = false, IsEditorPick = false,
                      Views = 3970, Likes = 244, Comments = 19,
                      Description = "Với nhu cầu ghi chú, học online và giải trí, iPad Air M3 đã đủ, nhưng chip và màn hình của dòng Pro tạo ra khoảng cách rõ rệt nếu bạn dùng máy 4-5 năm." },
                new { Title = "Apple Watch Series 10 đo giấc ngủ chính xác tới đâu?",
                      Author = "ledinhc", Category = "Đồng hồ thông minh",
                      Product = "Apple Watch Series 10", DaysAgo = 25,
                      IsHightLight = false, IsEditorPick = false,
                      Views = 3120, Likes = 198, Comments = 22,
                      Description = "So sánh kết quả đo giấc ngủ của đồng hồ với cảm nhận thực tế cho thấy các hãng vẫn đo giai đoạn ngủ với độ chính xác chỉ ở mức tương đối." },
                new { Title = "Sony ZV-E10 II: máy ảnh cho người mới quay video",
                      Author = "chuyengia.minh", Category = "Máy ảnh",
                      Product = "Sony ZV-E10 II", DaysAgo = 32,
                      IsHightLight = false, IsEditorPick = false,
                      Views = 2680, Likes = 176, Comments = 15,
                      Description = "Dù là dòng máy cho người mới, ZV-E10 II vẫn là cửa ngõ hợp lý vào hệ sinh thái ống kính Sony nhờ giá body dễ chịu và khả năng quay video tốt." },
                new { Title = "JBL Flip 7 mang đi du lịch: nhỏ mà có võ",
                      Author = "nguyenvana", Category = "Loa",
                      Product = "JBL Flip 7", DaysAgo = 40,
                      IsHightLight = false, IsEditorPick = false,
                      Views = 1940, Likes = 121, Comments = 9,
                      Description = "Một chiếc loa bỏ vừa túi áo nhưng vẫn đủ lấp đầy phòng khách sạn: tiêu chí chọn loa du lịch không chỉ là âm lượng mà còn là chống nước và pin." },
                // 4 bài chuyên gia lựa chọn thêm (IsEditorPick = true, tác giả là expert)
                new { Title = "MacBook Pro 14 M4: cỗ máy làm đồ họa đáng tiền nhất 2026?",
                      Author = "chuyengia.minh", Category = "Laptop",
                      Product = "MacBook Pro 14 M4", DaysAgo = 2,
                      IsHightLight = false, IsEditorPick = true,
                      Views = 8120, Likes = 486, Comments = 47,
                      Description = "Chip M4 Pro, màn hình mini-LED 120Hz và pin cả ngày: MacBook Pro 14 là lựa chọn của chuyên gia cho dân làm đồ họa và dựng video." },
                new { Title = "Sony A7C II: full-frame nhỏ gọn cho người thích xê dịch",
                      Author = "chuyengia.linh", Category = "Máy ảnh",
                      Product = "Sony A7C II", DaysAgo = 6,
                      IsHightLight = false, IsEditorPick = true,
                      Views = 5430, Likes = 354, Comments = 29,
                      Description = "Cảm biến full-frame 33MP trong thân máy nhỏ gọn, chống rung 5 trục: A7C II là máy ảnh chuyên gia khuyên mang theo mỗi chuyến đi." },
                new { Title = "AirPods Pro 2 sau 6 tháng: còn đáng mua không?",
                      Author = "chuyengia.minh", Category = "Tai nghe",
                      Product = "AirPods Pro 2", DaysAgo = 9,
                      IsHightLight = false, IsEditorPick = true,
                      Views = 6980, Likes = 412, Comments = 38,
                      Description = "Sau 6 tháng dùng hằng ngày, chống ồn và chất âm của AirPods Pro 2 vẫn giữ phong độ, nhưng pin đã bắt đầu giảm nhẹ so với lúc mới mua." },
                new { Title = "iPad Pro M4: máy tính bảng có thay được laptop?",
                      Author = "chuyengia.linh", Category = "Máy tính bảng",
                      Product = "iPad Pro M4", DaysAgo = 14,
                      IsHightLight = false, IsEditorPick = true,
                      Views = 4760, Likes = 298, Comments = 21,
                      Description = "Màn hình OLED và chip M4 rất mạnh, nhưng iPadOS vẫn là giới hạn lớn nhất nếu bạn muốn dùng iPad Pro M4 thay hoàn toàn laptop." },
            };

            foreach (var p in posts)
            {
                var exists = await context.Posts
                    .Find(x => x.Title == p.Title)
                    .AnyAsync();
                if (exists)
                    continue;

                var author = await context.Users
                    .Find(u => u.UserName == p.Author)
                    .FirstOrDefaultAsync()
                    ?? throw new InvalidOperationException(
                        $"Chưa seed tài khoản '{p.Author}'. Chạy UserSeeder trước.");

                var category = await context.Categories
                    .Find(c => c.NameCategory == p.Category)
                    .FirstOrDefaultAsync()
                    ?? throw new InvalidOperationException(
                        $"Chưa seed danh mục '{p.Category}'. Chạy CategorySeeder trước.");

                var product = await context.Products
                    .Find(x => x.Name == p.Product)
                    .FirstOrDefaultAsync()
                    ?? throw new InvalidOperationException(
                        $"Chưa seed sản phẩm '{p.Product}'. Chạy ProductSeeder trước.");

                await context.Posts.InsertOneAsync(new Post
                {
                    // Không set Id — BaseModels tự sinh UUID v7.
                    Title = p.Title,
                    Description = p.Description,
                    ThumbnailUrl = string.Empty,
                    AuthorId = author.Id,
                    CategoryId = category.Id,
                    ProductId = product.Id,
                    SearchText = ToSearchText($"{p.Title} {p.Description}"),
                    Visibility = PostVisibility.PostPublic,
                    IsHightLight = p.IsHightLight,
                    IsEditorPick = p.IsEditorPick,
                    Contents = [],
                    Rating = new Rating
                    {
                        ViewCount = p.Views,
                        LikeCount = p.Likes,
                        CommentCount = p.Comments,
                    },
                    PublicDate = DateTime.UtcNow.AddDays(-p.DaysAgo),
                });
            }
        }

        // Chuẩn hoá không dấu, lowercase — cùng kết quả với
        // TextHelper.NormalizeForSearch mà không phụ thuộc namespace của nó.
        private static string ToSearchText(string value)
        {
            var normalized = value.Normalize(NormalizationForm.FormD);
            var sb = new StringBuilder();
            foreach (var ch in normalized)
            {
                if (CharUnicodeInfo.GetUnicodeCategory(ch) != UnicodeCategory.NonSpacingMark)
                    sb.Append(ch);
            }
            return sb.ToString().Normalize(NormalizationForm.FormC)
                .Replace('đ', 'd').Replace('Đ', 'd')
                .ToLowerInvariant();
        }
    }
}