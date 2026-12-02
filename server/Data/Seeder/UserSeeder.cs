using Microsoft.AspNetCore.Identity;
using MongoDB.Driver;
using server.Common.Constants;
using server.Common.Enums;
using server.Data;
using server.Models;

namespace server.Data.Seeder
{
    /// <summary>
    /// Seed 5 tài khoản demo: 2 expert + 3 user thường.
    /// Gọi SAU RoleSeeder (cần RoleId đã được seed) và TRƯỚC
    /// ProductSeeder / PostSeeder (2 file đó tra Id theo UserName).
    /// Chạy lại nhiều lần cũng an toàn (đã có UserName thì bỏ qua).
    /// </summary>
    public static class UserSeeder
    {
        private const string ExpertPassword = "Expert@123";
        private const string UserPassword = "User@123";

        public static async Task SeedUsersAsync(
            MongoDbContext context,
            IPasswordHasher<User> passwordHasher)
        {
            var users = new[]
            {
                new { UserName = "chuyengia.minh", FullName = "Trần Quốc Minh",
                      Email = "minh.expert@techreview.local",
                      RoleId = RoleSeedConstant.ExpertRoleId, Password = ExpertPassword },
                new { UserName = "chuyengia.linh", FullName = "Phạm Thùy Linh",
                      Email = "linh.expert@techreview.local",
                      RoleId = RoleSeedConstant.ExpertRoleId, Password = ExpertPassword },
                new { UserName = "nguyenvana", FullName = "Nguyễn Văn An",
                      Email = "an.nguyen@techreview.local",
                      RoleId = RoleSeedConstant.UserRoleId, Password = UserPassword },
                new { UserName = "tranthib", FullName = "Trần Thị Bình",
                      Email = "binh.tran@techreview.local",
                      RoleId = RoleSeedConstant.UserRoleId, Password = UserPassword },
                new { UserName = "ledinhc", FullName = "Lê Đình Cường",
                      Email = "cuong.le@techreview.local",
                      RoleId = RoleSeedConstant.UserRoleId, Password = UserPassword },
            };

            foreach (var u in users)
            {
                var exists = await context.Users
                    .Find(x => x.UserName == u.UserName)
                    .AnyAsync();
                if (exists)
                    continue;

                var user = new User
                {
                    // Không set Id — BaseModels tự sinh UUID v7.
                    UserName = u.UserName,
                    FullName = u.FullName,
                    Email = u.Email,
                    AvatarUrl = string.Empty,
                    RoleId = u.RoleId,
                    Status = UserStatus.Active,
                };

                user.PasswordHash = passwordHasher.HashPassword(user, u.Password);

                await context.Users.InsertOneAsync(user);
            }
        }
    }
}