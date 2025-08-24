using System.ComponentModel.DataAnnotations;
using System.Security.Cryptography;
using System.Text.Json.Serialization;

namespace Nananom_Farm.Models
{
    public class Users : BaseModel
    {
        [Required(ErrorMessage = "FullName is required."), MinLength(3), MaxLength(50)]
        public string? FullName { get; set; }

        [Required(ErrorMessage = "Email is required"), EmailAddress]
        public string? Email { get; set; }

        [Required(ErrorMessage = "Password is required.")]
        [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d).{8,}$",
        ErrorMessage = "Password must be at least 8 chars long, contain uppercase, lowercase and a digit.")]
        public string? Password { get; set; }

        [Required(ErrorMessage = "Username is required."), MinLength(3), MaxLength(20)]
        public string? Username { get; set; }

        [JsonIgnore]
        public Roles? Role { get; set; }
        public string? RoleId { get; set; } // Foreign key for Roles

        public static string HashPassword(string password)
        {
            // generate a salt
            byte[] salt = RandomNumberGenerator.GetBytes(16);

            // derive key with PBKDF2
            var pbkdf2 = new Rfc2898DeriveBytes(password, salt, 100000, HashAlgorithmName.SHA256);
            byte[] hash = pbkdf2.GetBytes(32);

            byte[] hashBytes = new byte[48];
            Array.Copy(salt, 0, hashBytes, 0, 16);
            Array.Copy(hash, 0, hashBytes, 16, 32);

            return Convert.ToBase64String(hashBytes);
        }

        public static bool VerifyPassword(string password, string hashedPassword)
        {
            byte[] hashBytes = Convert.FromBase64String(hashedPassword);
            byte[] salt = new byte[16];
            Array.Copy(hashBytes, 0, salt, 0, 16);
            var pbkdf2 = new Rfc2898DeriveBytes(password, salt, 100000, HashAlgorithmName.SHA256);
            byte[] hash = pbkdf2.GetBytes(32);
            for (int i = 0; i < 32; i++)
            {
                if (hashBytes[i + 16] != hash[i])
                {
                    return false;
                }
            }
            return true;
        }
    }
}
