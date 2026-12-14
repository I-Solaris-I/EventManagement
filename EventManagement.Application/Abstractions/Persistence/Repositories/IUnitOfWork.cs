
namespace EventManagement.Application.Abstractions.Persistence.Repositories
{
    /// <summary>
    /// Интерфейс единицы работы
    /// </summary>
    public interface IUnitOfWork
    {
        /// <summary>
        /// Асинхронный метод сохранения изменения
        /// </summary>
        /// <param name="ct">Токен отмены</param>
        /// <returns></returns>
        Task<int> SaveChangesAsync(CancellationToken ct = default);
        /// <summary>
        /// Метод сохранения изменений
        /// </summary>
        /// <returns></returns>
        int SaveChanges();
    }
}
