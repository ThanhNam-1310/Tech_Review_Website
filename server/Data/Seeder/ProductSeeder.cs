using System.Globalization;
using System.Text;
using MongoDB.Driver;
using server.Data;
using server.Models;

namespace server.Data.Seeder
{
    /// <summary>
    /// Seed 80 sản phẩm demo: mỗi danh mục 10 sản phẩm,
    /// trong đó 6 do expert tạo (hiện badge "Chuyên gia bình chọn"),
    /// 4 do user thường tạo để đối chứng.
    /// Mỗi sản phẩm có đầy đủ giá trị thông số kỹ thuật theo đúng
    /// Specification đã seed cho danh mục đó (tra SpecificationId
    /// theo tên spec, kiểm tra đủ số lượng, thiếu thì báo lỗi rõ
    /// tên sản phẩm).
    /// Gọi SAU UserSeeder + CategorySeeder + SpecificationSeeder
    /// (tra Id theo UserName, NameCategory và tên spec),
    /// TRƯỚC PostSeeder.
    /// Không seed ảnh: ThumnaiUrl = "" (đúng chính tả field trong
    /// model Product), ProductImagesUrl = [].
    /// Chạy lại nhiều lần cũng an toàn (đã có Name thì bỏ qua).
    /// </summary>
    public static class ProductSeeder
    {
        // Thứ tự spec của từng danh mục — khớp với SpecificationSeeder.
        // Mảng Specs của mỗi sản phẩm phải cùng thứ tự và đủ số lượng.
        private static readonly Dictionary<string, string[]> SpecOrderByCategory = new()
        {
            ["Điện thoại"] = ["Màn hình", "Chip", "RAM", "Bộ nhớ trong", "Camera chính", "Pin"],
            ["Laptop"] = ["CPU", "RAM", "Ổ cứng", "Màn hình", "Card đồ họa", "Pin"],
            ["Máy tính bảng"] = ["Màn hình", "Chip", "RAM", "Bộ nhớ trong", "Pin"],
            ["Tai nghe"] = ["Driver", "Chống ồn", "Bluetooth", "Pin", "Trọng lượng"],
            ["Đồng hồ thông minh"] = ["Màn hình", "Pin", "Cảm biến sức khỏe", "Chống nước", "Tương thích"],
            ["Máy ảnh"] = ["Cảm biến", "Độ phân giải", "Quay video", "Lấy nét", "Trọng lượng"],
            ["Loa"] = ["Công suất", "Pin", "Chống nước", "Bluetooth"],
            ["Phụ kiện"] = ["Kết nối", "Tương thích", "Chất liệu", "Bảo hành"],
        };

        public static async Task SeedProductsAsync(MongoDbContext context)
        {
            // Nạp toàn bộ Specification đã seed, tra theo (CategoryId, Name).
            var allSpecs = await context.Specifications
                .Find(_ => true)
                .ToListAsync();
            var specIdByKey = allSpecs
                .ToDictionary(s => (s.CategoryId, s.Name), s => s.Id);

            var products = new[]
            {
                // Điện thoại — 10 sản phẩm (6 expert, 4 user)
                new { Name = "iPhone 16 Pro Max", Brand = "Apple",
                      Category = "Điện thoại", CreatedBy = "chuyengia.minh",
                      Price = 34990000m,
                      Description = "Điện thoại cao cấp của Apple với chip A18 Pro và camera 48MP.",
                      Specs = new[] { "6.9 inch ProMotion 120Hz", "A18 Pro", "8GB", "256GB", "48MP", "4685mAh" } },
                new { Name = "Samsung Galaxy S25 Ultra", Brand = "Samsung",
                      Category = "Điện thoại", CreatedBy = "chuyengia.linh",
                      Price = 31990000m,
                      Description = "Flagship của Samsung với bút S Pen, camera zoom 100x và Galaxy AI.",
                      Specs = new[] { "6.9 inch QHD+ 120Hz", "Snapdragon 8 Elite", "12GB", "256GB", "200MP", "5000mAh" } },
                new { Name = "iPhone 15", Brand = "Apple",
                      Category = "Điện thoại", CreatedBy = "chuyengia.minh",
                      Price = 19990000m,
                      Description = "iPhone thế hệ trước, chip A16 Bionic, camera chính 48MP.",
                      Specs = new[] { "6.1 inch Super Retina 60Hz", "A16 Bionic", "6GB", "128GB", "48MP", "3349mAh" } },
                new { Name = "Samsung Galaxy S24 FE", Brand = "Samsung",
                      Category = "Điện thoại", CreatedBy = "chuyengia.linh",
                      Price = 14990000m,
                      Description = "Bản FE giá mềm hơn của dòng S24, vẫn có Galaxy AI đầy đủ.",
                      Specs = new[] { "6.7 inch 120Hz", "Exynos 2400e", "8GB", "128GB", "50MP", "4700mAh" } },
                new { Name = "Vivo V50", Brand = "Vivo",
                      Category = "Điện thoại", CreatedBy = "chuyengia.minh",
                      Price = 12490000m,
                      Description = "Điện thoại chụp chân dung đẹp với camera Zeiss, pin silicon-carbon.",
                      Specs = new[] { "6.77 inch AMOLED 120Hz", "Snapdragon 7 Gen 3", "12GB", "256GB", "50MP Zeiss", "6000mAh" } },
                new { Name = "Honor 200 Pro", Brand = "Honor",
                      Category = "Điện thoại", CreatedBy = "chuyengia.linh",
                      Price = 13990000m,
                      Description = "Điện thoại tầm trung cao cấp, màn hình 120Hz, sạc nhanh 100W.",
                      Specs = new[] { "6.78 inch OLED 120Hz", "Snapdragon 8s Gen 3", "12GB", "512GB", "50MP", "5200mAh" } },
                new { Name = "Xiaomi 15T Pro", Brand = "Xiaomi",
                      Category = "Điện thoại", CreatedBy = "nguyenvana",
                      Price = 12990000m,
                      Description = "Điện thoại tầm trung cao cấp, chip flagship, camera Leica, sạc 120W.",
                      Specs = new[] { "6.67 inch AMOLED 144Hz", "Dimensity 9400+", "12GB", "512GB", "50MP Leica", "5500mAh" } },
                new { Name = "Google Pixel 9", Brand = "Google",
                      Category = "Điện thoại", CreatedBy = "tranthib",
                      Price = 18990000m,
                      Description = "Điện thoại Android thuần với camera tính toán và AI Gemini tích hợp.",
                      Specs = new[] { "6.3 inch OLED 120Hz", "Tensor G4", "12GB", "128GB", "50MP", "4700mAh" } },
                new { Name = "OPPO Reno 13", Brand = "OPPO",
                      Category = "Điện thoại", CreatedBy = "ledinhc",
                      Price = 11990000m,
                      Description = "Điện thoại mỏng nhẹ, chụp chân dung AI, chống nước IP69.",
                      Specs = new[] { "6.59 inch AMOLED 120Hz", "Dimensity 8350", "12GB", "256GB", "50MP", "5600mAh" } },
                new { Name = "Realme 14 Pro+", Brand = "Realme",
                      Category = "Điện thoại", CreatedBy = "nguyenvana",
                      Price = 10990000m,
                      Description = "Điện thoại pin lớn 6000mAh, màn hình cong, camera tiềm vọng.",
                      Specs = new[] { "6.83 inch AMOLED 120Hz", "Snapdragon 7s Gen 3", "12GB", "256GB", "50MP tiềm vọng", "6000mAh" } },

                // Laptop — 10 sản phẩm (6 expert, 4 user)
                new { Name = "MacBook Air M4", Brand = "Apple",
                      Category = "Laptop", CreatedBy = "chuyengia.minh",
                      Price = 27990000m,
                      Description = "Laptop mỏng nhẹ với chip M4, pin dùng cả ngày, màn hình Liquid Retina.",
                      Specs = new[] { "Apple M4", "16GB", "256GB SSD", "13.6 inch Liquid Retina", "GPU 10 nhân", "18 giờ" } },
                new { Name = "Dell XPS 13", Brand = "Dell",
                      Category = "Laptop", CreatedBy = "chuyengia.linh",
                      Price = 32990000m,
                      Description = "Laptop Windows cao cấp, màn hình InfinityEdge, vỏ nhôm nguyên khối.",
                      Specs = new[] { "Intel Core Ultra 7 258V", "32GB", "1TB SSD", "13.4 inch 3K", "Intel Arc", "18 giờ" } },
                new { Name = "MacBook Pro 14 M4", Brand = "Apple",
                      Category = "Laptop", CreatedBy = "chuyengia.minh",
                      Price = 42990000m,
                      Description = "Laptop hiệu năng cao cho dân làm đồ họa, màn hình mini-LED 120Hz.",
                      Specs = new[] { "Apple M4 Pro", "24GB", "512GB SSD", "14.2 inch mini-LED 120Hz", "GPU 20 nhân", "24 giờ" } },
                new { Name = "ASUS Zenbook 14", Brand = "ASUS",
                      Category = "Laptop", CreatedBy = "chuyengia.linh",
                      Price = 24990000m,
                      Description = "Laptop mỏng nhẹ dưới 1,3kg, màn hình OLED, pin 18 giờ.",
                      Specs = new[] { "Intel Core Ultra 7", "16GB", "512GB SSD", "14 inch OLED 2.8K", "Intel Arc", "18 giờ" } },
                new { Name = "MSI Cyborg 15", Brand = "MSI",
                      Category = "Laptop", CreatedBy = "chuyengia.minh",
                      Price = 18990000m,
                      Description = "Laptop gaming giá rẻ cho người mới nhập môn, card RTX 4060.",
                      Specs = new[] { "Intel Core i7-13620H", "16GB", "512GB SSD", "15.6 inch 144Hz", "RTX 4060", "6 giờ" } },
                new { Name = "Gigabyte A16", Brand = "Gigabyte",
                      Category = "Laptop", CreatedBy = "chuyengia.linh",
                      Price = 22990000m,
                      Description = "Laptop gaming cân bằng hiệu năng và tản nhiệt trong tầm giá.",
                      Specs = new[] { "Intel Core i7-13620H", "16GB", "512GB SSD", "16 inch 165Hz", "RTX 4060", "7 giờ" } },
                new { Name = "Lenovo ThinkPad X1 Carbon", Brand = "Lenovo",
                      Category = "Laptop", CreatedBy = "nguyenvana",
                      Price = 38990000m,
                      Description = "Laptop doanh nhân bền bỉ, bàn phím tốt nhất phân khúc, nhẹ 1,1kg.",
                      Specs = new[] { "Intel Core Ultra 7", "32GB", "1TB SSD", "14 inch 2.8K OLED", "Intel Arc", "15 giờ" } },
                new { Name = "HP Pavilion 15", Brand = "HP",
                      Category = "Laptop", CreatedBy = "tranthib",
                      Price = 16990000m,
                      Description = "Laptop văn phòng phổ thông, màn hình lớn 15,6 inch, giá dễ tiếp cận.",
                      Specs = new[] { "Intel Core i5-1335U", "8GB", "512GB SSD", "15.6 inch Full HD", "Intel Iris Xe", "8 giờ" } },
                new { Name = "Acer Swift Go 14", Brand = "Acer",
                      Category = "Laptop", CreatedBy = "ledinhc",
                      Price = 15990000m,
                      Description = "Laptop gọn nhẹ cho sinh viên, chip Intel Core Ultra, sạc nhanh.",
                      Specs = new[] { "Intel Core Ultra 5", "16GB", "512GB SSD", "14 inch 2.2K", "Intel Arc", "12 giờ" } },
                new { Name = "LG Gram 14", Brand = "LG",
                      Category = "Laptop", CreatedBy = "nguyenvana",
                      Price = 29990000m,
                      Description = "Laptop siêu nhẹ 999g, màn hình 2K, pin dùng cả ngày làm việc.",
                      Specs = new[] { "Intel Core Ultra 7", "16GB", "512GB SSD", "14 inch 2K", "Intel Arc", "20 giờ" } },

                // Máy tính bảng — 10 sản phẩm (6 expert, 4 user)
                new { Name = "iPad Air M3", Brand = "Apple",
                      Category = "Máy tính bảng", CreatedBy = "chuyengia.linh",
                      Price = 16990000m,
                      Description = "Máy tính bảng chip M3, hỗ trợ Apple Pencil Pro, màn hình 11 inch.",
                      Specs = new[] { "11 inch Liquid Retina", "Apple M3", "8GB", "128GB", "28.93Wh" } },
                new { Name = "iPad Gen 11", Brand = "Apple",
                      Category = "Máy tính bảng", CreatedBy = "chuyengia.minh",
                      Price = 9990000m,
                      Description = "iPad phổ thông cho sinh viên, đủ dùng cho ghi chú và học online.",
                      Specs = new[] { "11 inch Liquid Retina", "Apple A16", "6GB", "128GB", "28.93Wh" } },
                new { Name = "iPad Pro M4", Brand = "Apple",
                      Category = "Máy tính bảng", CreatedBy = "chuyengia.linh",
                      Price = 24990000m,
                      Description = "Máy tính bảng mạnh nhất của Apple, màn hình OLED, chip M4.",
                      Specs = new[] { "11 inch Ultra Retina XDR OLED", "Apple M4", "8GB", "256GB", "31.29Wh" } },
                new { Name = "Lenovo Tab P12", Brand = "Lenovo",
                      Category = "Máy tính bảng", CreatedBy = "chuyengia.minh",
                      Price = 7990000m,
                      Description = "Máy tính bảng màn hình 12,7 inch, kèm bút, giá tốt cho giải trí.",
                      Specs = new[] { "12.7 inch 3K", "Dimensity 7050", "8GB", "128GB", "10200mAh" } },
                new { Name = "OPPO Pad 3", Brand = "OPPO",
                      Category = "Máy tính bảng", CreatedBy = "chuyengia.linh",
                      Price = 9490000m,
                      Description = "Máy tính bảng màn hình 2K 144Hz, pin lớn, loa bốn kênh.",
                      Specs = new[] { "11.6 inch 2K 144Hz", "Dimensity 8350", "8GB", "256GB", "9510mAh" } },
                new { Name = "Honor Pad 9", Brand = "Honor",
                      Category = "Máy tính bảng", CreatedBy = "chuyengia.minh",
                      Price = 6990000m,
                      Description = "Máy tính bảng giá rẻ, màn hình lớn, loa tốt cho xem phim.",
                      Specs = new[] { "12.1 inch 2.5K", "Snapdragon 6 Gen 1", "8GB", "256GB", "8300mAh" } },
                new { Name = "Samsung Galaxy Tab S10 FE", Brand = "Samsung",
                      Category = "Máy tính bảng", CreatedBy = "nguyenvana",
                      Price = 12990000m,
                      Description = "Máy tính bảng kèm bút S Pen, màn hình 10,9 inch, chống nước IP68.",
                      Specs = new[] { "10.9 inch 90Hz", "Exynos 1580", "8GB", "128GB", "8000mAh" } },
                new { Name = "Xiaomi Pad 7", Brand = "Xiaomi",
                      Category = "Máy tính bảng", CreatedBy = "tranthib",
                      Price = 8990000m,
                      Description = "Máy tính bảng màn hình 3,2K 144Hz, chip Snapdragon 7+ Gen 3.",
                      Specs = new[] { "11.2 inch 3.2K 144Hz", "Snapdragon 7+ Gen 3", "8GB", "128GB", "8850mAh" } },
                new { Name = "Huawei MatePad 11.5", Brand = "Huawei",
                      Category = "Máy tính bảng", CreatedBy = "ledinhc",
                      Price = 7490000m,
                      Description = "Máy tính bảng màn hình PaperMatte chống chói, bút M-Pencil.",
                      Specs = new[] { "11.5 inch PaperMatte", "Kirin 8020", "8GB", "128GB", "10100mAh" } },
                new { Name = "TCL Tab 11", Brand = "TCL",
                      Category = "Máy tính bảng", CreatedBy = "nguyenvana",
                      Price = 5990000m,
                      Description = "Máy tính bảng phổ thông, màn hình NXTVISION, pin 8000mAh.",
                      Specs = new[] { "11 inch NXTVISION", "Helio P60", "4GB", "64GB", "8000mAh" } },

                // Tai nghe — 10 sản phẩm (6 expert, 4 user)
                new { Name = "Sony WH-1000XM6", Brand = "Sony",
                      Category = "Tai nghe", CreatedBy = "chuyengia.minh",
                      Price = 9490000m,
                      Description = "Tai nghe chống ồn chủ động đầu bảng của Sony, pin 30 giờ.",
                      Specs = new[] { "30mm", "ANC chủ động", "Bluetooth 5.3", "30 giờ", "254g" } },
                new { Name = "AirPods Pro 2", Brand = "Apple",
                      Category = "Tai nghe", CreatedBy = "chuyengia.linh",
                      Price = 5990000m,
                      Description = "Tai nghe true wireless của Apple, chống ồn chủ động, chip H2.",
                      Specs = new[] { "11mm", "ANC chủ động", "Bluetooth 5.3", "30 giờ (kèm hộp)", "5.3g mỗi bên" } },
                new { Name = "JBL Live Beam 3", Brand = "JBL",
                      Category = "Tai nghe", CreatedBy = "chuyengia.minh",
                      Price = 3990000m,
                      Description = "Tai nghe true wireless có màn hình cảm ứng trên hộp sạc.",
                      Specs = new[] { "10mm", "ANC thích ứng", "Bluetooth 5.3", "48 giờ (kèm hộp)", "5g mỗi bên" } },
                new { Name = "Bose QuietComfort Ultra", Brand = "Bose",
                      Category = "Tai nghe", CreatedBy = "chuyengia.linh",
                      Price = 7990000m,
                      Description = "Tai nghe chống ồn trùm đầu, âm thanh không gian, đeo êm cả ngày.",
                      Specs = new[] { "40mm", "ANC chủ động", "Bluetooth 5.3", "24 giờ", "254g" } },
                new { Name = "Sennheiser Momentum 4", Brand = "Sennheiser",
                      Category = "Tai nghe", CreatedBy = "chuyengia.minh",
                      Price = 6990000m,
                      Description = "Tai nghe audiophile, chất âm chi tiết, pin 60 giờ.",
                      Specs = new[] { "42mm", "ANC thích ứng", "Bluetooth 5.2", "60 giờ", "293g" } },
                new { Name = "Marshall Major V", Brand = "Marshall",
                      Category = "Tai nghe", CreatedBy = "chuyengia.linh",
                      Price = 3490000m,
                      Description = "Tai nghe on-ear phong cách cổ điển, pin 100 giờ, sạc không dây.",
                      Specs = new[] { "40mm", "Không", "Bluetooth 5.3", "100 giờ", "186g" } },
                new { Name = "Samsung Galaxy Buds 3 Pro", Brand = "Samsung",
                      Category = "Tai nghe", CreatedBy = "nguyenvana",
                      Price = 4990000m,
                      Description = "Tai nghe true wireless của Samsung, chống ồn AI, âm thanh 24-bit.",
                      Specs = new[] { "10.5mm", "ANC AI", "Bluetooth 5.4", "30 giờ (kèm hộp)", "5.4g mỗi bên" } },
                new { Name = "Soundcore Liberty 4 Pro", Brand = "Anker",
                      Category = "Tai nghe", CreatedBy = "tranthib",
                      Price = 2990000m,
                      Description = "Tai nghe true wireless chống ồn thích ứng, sạc nhanh 5 phút dùng 4 giờ.",
                      Specs = new[] { "10.5mm + 4.6mm", "ANC thích ứng", "Bluetooth 5.3", "40 giờ (kèm hộp)", "5.5g mỗi bên" } },
                new { Name = "Edifier NeoBuds Pro 2", Brand = "Edifier",
                      Category = "Tai nghe", CreatedBy = "ledinhc",
                      Price = 2490000m,
                      Description = "Tai nghe true wireless Hi-Res, chống ồn -50dB, giá tốt.",
                      Specs = new[] { "10mm + Knowles BA", "ANC -50dB", "Bluetooth 5.3", "22 giờ (kèm hộp)", "4.5g mỗi bên" } },
                new { Name = "Baseus Bowie MA10", Brand = "Baseus",
                      Category = "Tai nghe", CreatedBy = "nguyenvana",
                      Price = 1490000m,
                      Description = "Tai nghe true wireless giá rẻ, chống ồn, pin 8 giờ mỗi lần sạc.",
                      Specs = new[] { "10mm", "ANC chủ động", "Bluetooth 5.3", "32 giờ (kèm hộp)", "4.5g mỗi bên" } },

                // Đồng hồ thông minh — 10 sản phẩm (6 expert, 4 user)
                new { Name = "Apple Watch Series 10", Brand = "Apple",
                      Category = "Đồng hồ thông minh", CreatedBy = "chuyengia.minh",
                      Price = 10990000m,
                      Description = "Đồng hồ thông minh màn hình lớn hơn, đo giấc ngủ và nhịp tim.",
                      Specs = new[] { "1.96 inch OLED", "36 giờ", "Nhịp tim, giấc ngủ, ECG", "WR50", "iOS" } },
                new { Name = "Apple Watch SE 2", Brand = "Apple",
                      Category = "Đồng hồ thông minh", CreatedBy = "chuyengia.linh",
                      Price = 6490000m,
                      Description = "Đồng hồ thông minh giá mềm của Apple, đủ tính năng sức khỏe cơ bản.",
                      Specs = new[] { "1.78 inch OLED", "18 giờ", "Nhịp tim, giấc ngủ", "WR50", "iOS" } },
                new { Name = "Huawei Watch GT 5", Brand = "Huawei",
                      Category = "Đồng hồ thông minh", CreatedBy = "chuyengia.minh",
                      Price = 5490000m,
                      Description = "Đồng hồ pin 14 ngày, đo giấc ngủ và nhịp tim chính xác.",
                      Specs = new[] { "1.43 inch AMOLED", "14 ngày", "TruSeen, giấc ngủ", "5ATM", "Android, iOS" } },
                new { Name = "Garmin Forerunner 165", Brand = "Garmin",
                      Category = "Đồng hồ thông minh", CreatedBy = "chuyengia.linh",
                      Price = 6990000m,
                      Description = "Đồng hồ chạy bộ với GPS chính xác, màn hình AMOLED.",
                      Specs = new[] { "1.2 inch AMOLED", "11 ngày", "Nhịp tim, giấc ngủ, HRV", "5ATM", "Android, iOS" } },
                new { Name = "OPPO Watch X", Brand = "OPPO",
                      Category = "Đồng hồ thông minh", CreatedBy = "chuyengia.minh",
                      Price = 6490000m,
                      Description = "Đồng hồ Wear OS, chip kép, pin 4 ngày ở chế độ thông minh.",
                      Specs = new[] { "1.43 inch AMOLED", "4 ngày", "Nhịp tim, giấc ngủ, SpO2", "5ATM", "Android" } },
                new { Name = "TicWatch Pro 5", Brand = "Mobvoi",
                      Category = "Đồng hồ thông minh", CreatedBy = "chuyengia.linh",
                      Price = 7490000m,
                      Description = "Đồng hồ Wear OS màn hình kép, pin 80 giờ, đo sức khỏe đầy đủ.",
                      Specs = new[] { "1.43 inch AMOLED kép", "80 giờ", "Nhịp tim, giấc ngủ, SpO2", "5ATM", "Android, iOS" } },
                new { Name = "Samsung Galaxy Watch 7", Brand = "Samsung",
                      Category = "Đồng hồ thông minh", CreatedBy = "nguyenvana",
                      Price = 7490000m,
                      Description = "Đồng hồ đo sức khỏe với cảm biến BioActive, AI phân tích giấc ngủ.",
                      Specs = new[] { "1.5 inch Super AMOLED", "40 giờ", "BioActive, giấc ngủ AI", "5ATM + IP68", "Android" } },
                new { Name = "Xiaomi Watch S4", Brand = "Xiaomi",
                      Category = "Đồng hồ thông minh", CreatedBy = "tranthib",
                      Price = 3490000m,
                      Description = "Đồng hồ màn hình AMOLED, pin 15 ngày, giá dễ tiếp cận.",
                      Specs = new[] { "1.43 inch AMOLED", "15 ngày", "Nhịp tim, giấc ngủ, SpO2", "5ATM", "Android, iOS" } },
                new { Name = "Amazfit GTR 4", Brand = "Amazfit",
                      Category = "Đồng hồ thông minh", CreatedBy = "ledinhc",
                      Price = 3990000m,
                      Description = "Đồng hồ thể thao GPS băng tần kép, pin 14 ngày.",
                      Specs = new[] { "1.43 inch AMOLED", "14 ngày", "BioTracker, giấc ngủ", "5ATM", "Android, iOS" } },
                new { Name = "Fitbit Charge 6", Brand = "Fitbit",
                      Category = "Đồng hồ thông minh", CreatedBy = "nguyenvana",
                      Price = 3990000m,
                      Description = "Vòng đeo sức khỏe đo nhịp tim, giấc ngủ và mức độ căng thẳng.",
                      Specs = new[] { "1.04 inch AMOLED", "7 ngày", "Nhịp tim, giấc ngủ, căng thẳng", "WR50", "Android, iOS" } },

                // Máy ảnh — 10 sản phẩm (6 expert, 4 user)
                new { Name = "Sony ZV-E10 II", Brand = "Sony",
                      Category = "Máy ảnh", CreatedBy = "chuyengia.linh",
                      Price = 18990000m,
                      Description = "Máy ảnh mirrorless cho người quay video, lấy nét mắt theo thời gian thực.",
                      Specs = new[] { "APS-C CMOS", "26MP", "4K 60fps", "Lấy nét mắt real-time", "377g" } },
                new { Name = "Sony A6400", Brand = "Sony",
                      Category = "Máy ảnh", CreatedBy = "chuyengia.minh",
                      Price = 19990000m,
                      Description = "Máy ảnh mirrorless nhỏ gọn, lấy nét nhanh, quay 4K.",
                      Specs = new[] { "APS-C CMOS", "24.2MP", "4K 30fps", "Lấy nét mắt real-time", "403g" } },
                new { Name = "Fujifilm X100VI", Brand = "Fujifilm",
                      Category = "Máy ảnh", CreatedBy = "chuyengia.linh",
                      Price = 42990000m,
                      Description = "Máy ảnh compact ống kính cố định, màu film giả lập nổi tiếng.",
                      Specs = new[] { "APS-C X-Trans 5", "40.2MP", "6.2K 30fps", "Lấy nét mắt", "521g" } },
                new { Name = "Nikon Z30", Brand = "Nikon",
                      Category = "Máy ảnh", CreatedBy = "chuyengia.minh",
                      Price = 14990000m,
                      Description = "Máy ảnh mirrorless cho vlogger, màn hình lật, quay 4K không crop.",
                      Specs = new[] { "APS-C CMOS", "20.9MP", "4K 30fps", "Lấy nét mắt", "405g" } },
                new { Name = "Canon EOS R8", Brand = "Canon",
                      Category = "Máy ảnh", CreatedBy = "chuyengia.linh",
                      Price = 39990000m,
                      Description = "Máy ảnh full-frame nhẹ nhất của Canon, quay 4K 60fps.",
                      Specs = new[] { "Full-frame CMOS", "24.2MP", "4K 60fps", "Dual Pixel CMOS AF II", "461g" } },
                new { Name = "Sony A7C II", Brand = "Sony",
                      Category = "Máy ảnh", CreatedBy = "chuyengia.minh",
                      Price = 47990000m,
                      Description = "Máy ảnh full-frame nhỏ gọn, cảm biến 33MP, chống rung 5 trục.",
                      Specs = new[] { "Full-frame CMOS", "33MP", "4K 60fps", "Lấy nét mắt AI", "514g" } },
                new { Name = "Canon EOS R50", Brand = "Canon",
                      Category = "Máy ảnh", CreatedBy = "nguyenvana",
                      Price = 15990000m,
                      Description = "Máy ảnh mirrorless cho người mới, lấy nét mắt, quay video dọc.",
                      Specs = new[] { "APS-C CMOS", "24.2MP", "4K 30fps", "Dual Pixel CMOS AF II", "375g" } },
                new { Name = "Panasonic Lumix G100D", Brand = "Panasonic",
                      Category = "Máy ảnh", CreatedBy = "tranthib",
                      Price = 12990000m,
                      Description = "Máy ảnh nhỏ nhẹ cho vlog, mic định hướng, quay 4K.",
                      Specs = new[] { "Micro Four Thirds", "20.3MP", "4K 30fps", "Lấy nét tương phản", "412g" } },
                new { Name = "Fujifilm X-T30 II", Brand = "Fujifilm",
                      Category = "Máy ảnh", CreatedBy = "ledinhc",
                      Price = 21990000m,
                      Description = "Máy ảnh retro, cảm biến APS-C 26MP, giả lập màu film.",
                      Specs = new[] { "APS-C X-Trans 4", "26.1MP", "4K 30fps", "Lấy nét mắt", "378g" } },
                new { Name = "DJI Osmo Pocket 3", Brand = "DJI",
                      Category = "Máy ảnh", CreatedBy = "nguyenvana",
                      Price = 12490000m,
                      Description = "Camera gimbal bỏ túi, quay 4K 120fps, chống rung 3 trục.",
                      Specs = new[] { "1 inch CMOS", "9.4MP", "4K 120fps", "Lấy nét theo chủ thể", "179g" } },

                // Loa — 10 sản phẩm (6 expert, 4 user)
                new { Name = "JBL Charge 6", Brand = "JBL",
                      Category = "Loa", CreatedBy = "chuyengia.minh",
                      Price = 4490000m,
                      Description = "Loa bluetooth pin 28 giờ, chống nước IP68, sạc ngược điện thoại.",
                      Specs = new[] { "45W", "28 giờ", "IP68", "Bluetooth 5.4" } },
                new { Name = "Marshall Emberton III", Brand = "Marshall",
                      Category = "Loa", CreatedBy = "chuyengia.linh",
                      Price = 4990000m,
                      Description = "Loa bluetooth nhỏ gọn, âm thanh 360 độ, pin 32 giờ.",
                      Specs = new[] { "20W", "32 giờ", "IP67", "Bluetooth 5.3" } },
                new { Name = "Harman Kardon Onyx Studio 9", Brand = "Harman Kardon",
                      Category = "Loa", CreatedBy = "chuyengia.minh",
                      Price = 7990000m,
                      Description = "Loa để bàn âm thanh chi tiết, thiết kế tròn đặc trưng.",
                      Specs = new[] { "50W", "8 giờ", "Không", "Bluetooth 5.3" } },
                new { Name = "Bose SoundLink Flex 2", Brand = "Bose",
                      Category = "Loa", CreatedBy = "chuyengia.linh",
                      Price = 3490000m,
                      Description = "Loa bluetooth chống nước, âm bass tốt trong thân hình nhỏ.",
                      Specs = new[] { "20W", "12 giờ", "IP67", "Bluetooth 5.3" } },
                new { Name = "Tronsmart T7", Brand = "Tronsmart",
                      Category = "Loa", CreatedBy = "chuyengia.minh",
                      Price = 1790000m,
                      Description = "Loa bluetooth giá rẻ, đèn LED, pin 12 giờ, chống nước IPX7.",
                      Specs = new[] { "30W", "12 giờ", "IPX7", "Bluetooth 5.3" } },
                new { Name = "Edifier MP230", Brand = "Edifier",
                      Category = "Loa", CreatedBy = "chuyengia.linh",
                      Price = 2490000m,
                      Description = "Loa bluetooth phong cách retro, âm ấm, pin 10 giờ.",
                      Specs = new[] { "20W", "10 giờ", "Không", "Bluetooth 5.0" } },
                new { Name = "JBL Flip 7", Brand = "JBL",
                      Category = "Loa", CreatedBy = "tranthib",
                      Price = 3490000m,
                      Description = "Loa bluetooth chống nước IP68, pin 14 giờ, mang đi du lịch.",
                      Specs = new[] { "25W", "14 giờ", "IP68", "Bluetooth 5.4" } },
                new { Name = "Sony SRS-XB100", Brand = "Sony",
                      Category = "Loa", CreatedBy = "nguyenvana",
                      Price = 1490000m,
                      Description = "Loa bluetooth mini bỏ túi, pin 16 giờ, chống nước IP67.",
                      Specs = new[] { "5W", "16 giờ", "IP67", "Bluetooth 5.3" } },
                new { Name = "Anker Soundcore Boom 2", Brand = "Anker",
                      Category = "Loa", CreatedBy = "ledinhc",
                      Price = 2990000m,
                      Description = "Loa bluetooth ngoài trời, công suất 60W, chống nước IPX7.",
                      Specs = new[] { "60W", "24 giờ", "IPX7", "Bluetooth 5.3" } },
                new { Name = "Xiaomi Sound Outdoor", Brand = "Xiaomi",
                      Category = "Loa", CreatedBy = "nguyenvana",
                      Price = 1990000m,
                      Description = "Loa bluetooth giá tốt, pin 12 giờ, ghép đôi stereo.",
                      Specs = new[] { "30W", "12 giờ", "IP67", "Bluetooth 5.3" } },

                // Phụ kiện — 10 sản phẩm (6 expert, 4 user)
                new { Name = "Logitech MX Keys S", Brand = "Logitech",
                      Category = "Phụ kiện", CreatedBy = "chuyengia.minh",
                      Price = 2990000m,
                      Description = "Bàn phím văn phòng cao cấp, phím bấm êm, đèn nền thông minh.",
                      Specs = new[] { "Bluetooth, USB-C", "Windows, macOS", "Nhựa, kim loại", "12 tháng" } },
                new { Name = "Apple Magic Mouse", Brand = "Apple",
                      Category = "Phụ kiện", CreatedBy = "chuyengia.linh",
                      Price = 1990000m,
                      Description = "Chuột cảm ứng đa điểm của Apple, sạc qua cổng Lightning.",
                      Specs = new[] { "Bluetooth, Lightning", "macOS", "Nhựa, kính", "12 tháng" } },
                new { Name = "Keychron K2 Max", Brand = "Keychron",
                      Category = "Phụ kiện", CreatedBy = "chuyengia.minh",
                      Price = 2490000m,
                      Description = "Bàn phím cơ hot-swap, kết nối bluetooth và dây, pin 40 giờ.",
                      Specs = new[] { "Bluetooth, 2.4GHz, USB-C", "Windows, macOS", "Nhựa ABS, PBT", "12 tháng" } },
                new { Name = "Ugreen Nexode 100W", Brand = "Ugreen",
                      Category = "Phụ kiện", CreatedBy = "chuyengia.linh",
                      Price = 1490000m,
                      Description = "Củ sạc GaN 100W 4 cổng, sạc được cả laptop và điện thoại.",
                      Specs = new[] { "USB-C x3, USB-A", "Laptop, điện thoại", "Nhựa PC chống cháy", "24 tháng" } },
                new { Name = "Samsung SSD T7 Shield 1TB", Brand = "Samsung",
                      Category = "Phụ kiện", CreatedBy = "chuyengia.minh",
                      Price = 2990000m,
                      Description = "Ổ cứng di động SSD chống sốc, chống nước, tốc độ 1050MB/s.",
                      Specs = new[] { "USB-C 3.2 Gen 2", "Windows, macOS, Android", "Nhôm, cao su", "36 tháng" } },
                new { Name = "HyperX Cloud II", Brand = "HyperX",
                      Category = "Phụ kiện", CreatedBy = "chuyengia.linh",
                      Price = 2190000m,
                      Description = "Tai nghe gaming âm thanh vòm 7.1, mic tháo rời, đeo êm.",
                      Specs = new[] { "Jack 3.5mm, USB", "PC, PS, Xbox", "Da, nhôm", "24 tháng" } },
                new { Name = "Logitech MX Master 3S", Brand = "Logitech",
                      Category = "Phụ kiện", CreatedBy = "ledinhc",
                      Price = 2590000m,
                      Description = "Chuột văn phòng cao cấp, cuộn êm, kết nối đa thiết bị.",
                      Specs = new[] { "Bluetooth, USB-C", "Windows, macOS", "Nhựa, cao su", "12 tháng" } },
                new { Name = "Keychron K8 Pro", Brand = "Keychron",
                      Category = "Phụ kiện", CreatedBy = "nguyenvana",
                      Price = 2390000m,
                      Description = "Bàn phím cơ custom, hot-swap, kết nối bluetooth và dây.",
                      Specs = new[] { "Bluetooth, 2.4GHz, USB-C", "Windows, macOS", "Nhựa ABS", "12 tháng" } },
                new { Name = "Anker 737 GaNPrime 120W", Brand = "Anker",
                      Category = "Phụ kiện", CreatedBy = "tranthib",
                      Price = 2190000m,
                      Description = "Củ sạc GaN 120W, màn hình hiển thị công suất, 3 cổng.",
                      Specs = new[] { "USB-C x2, USB-A", "Laptop, điện thoại", "Nhựa PC", "24 tháng" } },
                new { Name = "Logitech Brio 100", Brand = "Logitech",
                      Category = "Phụ kiện", CreatedBy = "nguyenvana",
                      Price = 1090000m,
                      Description = "Webcam Full HD cho họp online, tự cân bằng sáng.",
                      Specs = new[] { "USB-A", "Windows, macOS", "Nhựa", "12 tháng" } },
            };

            foreach (var p in products)
            {
                var exists = await context.Products
                    .Find(x => x.Name == p.Name)
                    .AnyAsync();
                if (exists)
                    continue;

                var category = await context.Categories
                    .Find(c => c.NameCategory == p.Category)
                    .FirstOrDefaultAsync()
                    ?? throw new InvalidOperationException(
                        $"Chưa seed danh mục '{p.Category}'. Chạy CategorySeeder trước.");

                var creator = await context.Users
                    .Find(u => u.UserName == p.CreatedBy)
                    .FirstOrDefaultAsync()
                    ?? throw new InvalidOperationException(
                        $"Chưa seed tài khoản '{p.CreatedBy}'. Chạy UserSeeder trước.");

                if (!SpecOrderByCategory.TryGetValue(p.Category, out var specNames))
                    throw new InvalidOperationException(
                        $"Chưa định nghĩa thứ tự spec cho danh mục '{p.Category}'.");

                if (p.Specs.Length != specNames.Length)
                    throw new InvalidOperationException(
                        $"Sản phẩm '{p.Name}' có {p.Specs.Length} giá trị spec, cần {specNames.Length} theo danh mục '{p.Category}'.");

                var specifications = specNames.Select((name, i) =>
                {
                    if (!specIdByKey.TryGetValue((category.Id, name), out var specId))
                        throw new InvalidOperationException(
                            $"Chưa seed spec '{name}' cho danh mục '{p.Category}'. Chạy SpecificationSeeder trước.");

                    return new Product_Specification
                    {
                        SpecificationId = specId,
                        Value = p.Specs[i],
                    };
                }).ToList();

                await context.Products.InsertOneAsync(new Product
                {
                    // Không set Id — BaseModels tự sinh UUID v7.
                    Name = p.Name,
                    Brand = p.Brand,
                    CategoryId = category.Id,
                    CreatedById = creator.Id,
                    Description = p.Description,
                    SearchText = ToSearchText($"{p.Name} {p.Description} {p.Brand}"),
                    Price = p.Price,
                    ThumnaiUrl = string.Empty,
                    IsDeleted = false,
                    Rating = new Rating(),
                    ProductImagesUrl = [],
                    Specifications = specifications,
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