using EventManagement.Application.DTOs;

namespace EventManagement.Application.Abstractions.Services
{
    /// <summary>
    /// Интерфейс сервиса для работы с мероприятиями
    /// </summary>
    public interface IEventService
    {
        /// <summary>
        /// Создание мероприятия
        /// </summary>
        /// <param name="model">Модель мероприятия</param>      
        /// <param name="ct">Токен отмены</param>
        /// <returns></returns>
        Task<Guid> CreateEventAsync(CreateEventDTO model, CancellationToken ct = default);
        /// <summary>
        /// Обновить мероприятие
        /// </summary>
        /// <param name="id">Идентификатор мероприятия</param>
        /// <param name="model">Модель обновления</param>
        /// <param name="ct">Токен отмены</param>
        Task UpdateEventAsync(Guid id, UpdateEventDTO model, CancellationToken ct = default);
        /// <summary>
        /// Получение всех мероприятий
        /// </summary>
        /// <param name="ct">Токен отмены</param>
        /// <returns></returns>
        Task<List<EventDTO>> GetAllEventsAsync(CancellationToken ct = default);
        /// <summary>
        /// Получить мероприятия по фильтру с пагинацией
        /// </summary>
        /// <param name="model">Модель фильтра</param>
        /// <param name="ct">Токен отмены</param>
        /// <returns></returns>
        Task<PaginatedResultDto<EventDTO>> GetFilteredEventsAsync(EventFilterDTO model, CancellationToken ct = default);
        /// <summary>
        /// Получить мероприятие по ID
        /// </summary>
        /// <param name="id">Идентификатор мероприятия</param>
        /// <param name="ct">Токен отмены</param>
        /// <returns></returns>
        Task<EventDTO> GetEventByIdAsync(Guid id, CancellationToken ct = default);
        /// <summary>
        /// Удаление мероприятия
        /// </summary>
        /// <param name="id">Идентификатор мероприятия</param>
        /// <param name="ct">Токен отмены</param>
        Task RemoveEventAsync(Guid id, CancellationToken ct = default);

    }



}
