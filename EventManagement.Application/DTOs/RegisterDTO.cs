using EventManagement.Domain.Entities;

namespace EventManagement.Application.DTOs
{
    /// <summary>
    /// Модель регистрации
    /// </summary>
    /// <param name="Login">Логин</param>
    /// <param name="Password">Пароль</param>
    /// <param name="Role">Роль пользователя</param>
    public record RegisterDTO(string Login, string Password, UserRole Role = UserRole.User);
    /// <summary>
    /// Модель аутентификации
    /// </summary>
    /// <param name="Login">Логин</param>
    /// <param name="Password">Пароль</param>
    public record AuthDTO(string Login, string Password);


}
