using EventManagement.Domain.Entities;

namespace EventManagement.Application.Abstractions.Persistence.Repositories
{
    /// <summary>
    /// Интерфейс репозитория пользователей
    /// </summary>
    public interface IAsyncUserRepository
    {
        /// <summary>
        /// Получить пользоывткл по его логину
        /// </summary>
        /// <param name="login">Логин пользователя</param>
        /// <param name="ct">Токен отмены</param>
        /// <returns></returns>
        Task<User?> GetByLoginAsync(string login, CancellationToken ct = default);

        /// <summary>
        /// Добавить нового пользователя
        /// </summary>
        /// <param name="data">Данные пользователя</param>
        void Add(User data);
        /// <summary>
        /// Наличие пользователя по логину
        /// </summary>
        /// <param name="login">Логин пользователя</param>
        /// <param name="ct">Токен отмены</param>
        /// <returns></returns>
        Task<bool> IsExistsByLoginAsync(string login, CancellationToken ct = default);


    }
}
