using Kanban_App.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Kanban_App.Data
{
    public static class DbInitializer
    {
        public static void Initialize()
        {
            using var db = new AppDbContext();
            db.Database.EnsureCreated();

            if (!db.Users.Any())
            {
                var defaultUser = new UserModel
                {
                    Username = "admin",
                    PasswordHash = HashPassword("admin123")
                };

                db.Users.Add(defaultUser);
                db.SaveChanges();
            }
        }

        public static string HashPassword(string password)
        {
            using var sha = SHA256.Create();
            var hash = sha.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(hash);
        }

        public static bool VerifyPassword(string input, string storedHash)
        {
            return HashPassword(input) == storedHash;
        }
    }
}
