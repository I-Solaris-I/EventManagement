
using EventManagement.Application.DTOs;
using EventManagement.Domain.Entities;

namespace EventManagement.Application.Abstractions.Persistence.Repositories
{
    /// <summary>
    /// Асинхронный интерфейс репозитория мероприятий
    /// </summary>
    public interface IAsyncEventRepository : IAsyncRepository<Event>
    {
        /// <summary>
        /// Получения всех мероприятий с учётом фильтра
        /// </summary>
        /// <param name="filterData">Фильтр мероприятий</param>
        /// <param name="ct">Токен отмены</param>
        /// <returns></returns>
        Task<PaginatedResultDto<Event>> GetAllPaginatedAsync(EventFilterDTO filterData, CancellationToken ct = default);
    }
}
