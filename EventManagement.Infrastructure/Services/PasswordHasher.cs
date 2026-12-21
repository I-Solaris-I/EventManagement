using EventManagement.Application.Abstractions.Services;
using System.Security.Cryptography;
using System.Text;

namespace EventManagement.Infrastructure.Services
{
    /// <summary>
    /// Хэшер паролей
    /// </summary>
    public class PasswordHasher : IPasswordHasher
    {
        /// <inheritdoc></inheritdoc>/>
        public string HashPassword(string password)
        {
            var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(password));
            return Convert.ToHexString(bytes);
        }

        public bool VerifyPassword(string password, string passwordHash)
        {
            return HashPassword(password) == passwordHash;
        }
    }
}
