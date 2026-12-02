using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using server.Data;
using server.Data.Seeder;
using server.Models;

namespace server.Configurations
{
    /// <summary>
    /// File chung chạy tất cả seeder theo đúng thứ tự phụ thuộc:
    /// Permission -> Role -> Admin -> User -> Category
    /// -> Specification -> Product -> Post.
    /// Đặt ở server/Configurations/DatabaseSeeder.cs.
    /// File này thay luôn DemoDataSeeder (File 6) — không cần copy File 6 nữa.
    /// Trong Program.cs chỉ còn 1 dòng gọi (xem cuối file).
    /// </summary>
    public static class DatabaseSeeder
    {
        public static async Task SeedAsync(WebApplication app)
        {
            using var scope = app.Services.CreateScope();
            var context = scope.ServiceProvider
                .GetRequiredService<MongoDbContext>();
            var passwordHasher = scope.ServiceProvider
                .GetRequiredService<IPasswordHasher<User>>();

            // Seeder hệ thống — chạy trước
            await PermissionSeeder.SeedPermissionAsync(context);
            await RoleSeeder.SeedRoleAsync(context);
            await AdminSeeder.SeedAdminAsync(context, passwordHasher);

            // Seeder demo — chạy sau, theo thứ tự phụ thuộc
            await UserSeeder.SeedUsersAsync(context, passwordHasher);
            await CategorySeeder.SeedCategoriesAsync(context);
            await SpecificationSeeder.SeedSpecificationsAsync(context);
            await ProductSeeder.SeedProductsAsync(context);
            await PostSeeder.SeedPostsAsync(context);
        }
    }
}