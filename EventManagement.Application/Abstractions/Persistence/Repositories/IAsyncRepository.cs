namespace EventManagement.Application.Abstractions.Persistence.Repositories
{
    /// <summary>
    /// Интерфейс асинхронного репозитория
    /// </summary>
    /// <typeparam name="T">Тип сущности</typeparam>
    public interface IAsyncRepository<T> where T : class
    {
        /// <summary>
        /// Получить все сущности типа Т
        /// </summary>
        /// <param name="ct"></param>
        /// <returns></returns>
        Task<IEnumerable<T>> GetAllAsync(CancellationToken ct = default);
        /// <summary>
        /// Получить сущность по идентификатору
        /// </summary>
        /// <param name="id">Идентификатор сущности</param>
        /// <param name="ct">Токен отмены</param>
        /// <returns></returns>
        Task<T?> GetByIdAsync(Guid id, CancellationToken ct = default);
        /// <summary>
        /// Добавить сущность
        /// </summary>
        /// <param name="data">Сущность для добавления</param>
        void Add(T data);
        /// <summary>
        /// Обновить сущность
        /// </summary>
        /// <param name="data">Обновляемая сущность</param>
        void Update(T data);
        /// <summary>
        /// Удаление сущности
        /// </summary>
        /// <param name="id">Идентификатор сущности</param>
        void Remove(Guid id);
        /// <summary>
        /// Проверка существования сущности по идентификатору
        /// </summary>
        /// <param name="id">Идентификатор сущности</param>
        /// <param name="ct">Токен отмены</param>
        /// <returns></returns>
        Task<bool> IsExistsAsync(Guid id, CancellationToken ct = default);
    }

   
}
