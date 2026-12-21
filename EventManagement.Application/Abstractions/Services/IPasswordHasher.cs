
namespace EventManagement.Application.Abstractions.Services
{
    /// <summary>
    /// Сервис хэширования паролей
    /// </summary>
    public interface IPasswordHasher
    {
        /// <summary>
        /// Хешер паролей
        /// </summary>
        /// <param name="password">Пароль</param>
        /// <returns>Хеш пароля</returns>
        string HashPassword(string password);
        /// <summary>
        /// Проверка пароля
        /// </summary>
        /// <param name="password"></param>
        /// <param name="passwordHash"></param>
        /// <returns></returns>

        bool VerifyPassword(string password, string passwordHash);
    }
}
