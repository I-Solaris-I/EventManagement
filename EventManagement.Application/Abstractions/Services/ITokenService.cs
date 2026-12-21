using EventManagement.Domain.Entities;

namespace EventManagement.Application.Abstractions.Services
{
    /// <summary>
    /// Сервис работы с токеном
    /// </summary>
    public interface ITokenService
    {
        /// <summary>
        /// Генерация токена
        /// </summary>
        /// <param name="userId">Идентификатор пользователя</param>
        /// <param name="role">Роль пользователя</param>
        /// <returns></returns>
        string GenerateToken(Guid userId, UserRole role);
    }
}
