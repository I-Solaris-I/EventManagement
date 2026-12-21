
using EventManagement.Application.DTOs;

namespace EventManagement.Application.Abstractions.Services
{
    /// <summary>
    /// Сервис аутентификации
    /// </summary>
    public interface IAuthService
    {
        /// <summary>
        /// Регистрация
        /// </summary>
        /// <param name="data">Модель регистрации</param>
        /// <param name="ct">Токен отмены</param>
        /// <returns></returns>
        Task RegisterAsync(RegisterDTO data, CancellationToken ct = default);
        
        /// <summary>
        /// Аутентификация пользователя
        /// </summary>
        /// <param name="data">Модель аутентификации</param>
        /// <param name="ct">Токен отмены</param>
        /// <returns></returns>
        Task<string> LoginAsync(AuthDTO data, CancellationToken ct=default);
    }
}
