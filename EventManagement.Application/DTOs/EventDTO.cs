using EventManagement.Domain.Entities;

namespace EventManagement.Application.DTOs
{
    /// <summary>
    /// Базовый интерфейс DTO
    /// </summary>
    public interface IEventDTO
    {
        /// <summary>
        /// Наименование мероприятия
        /// </summary>
        string Title { get; }
        /// <summary>
        /// Дата начала мероприятия
        /// </summary>
        DateTime StartAt { get; }
        /// <summary>
        /// Дата окончания мероприятия
        /// </summary>
        DateTime EndAt { get; }
    }
    /// <summary>
    /// DTO - модель для выдачи клиенту
    /// </summary>
    /// <param name="Id">Идентификатор мероприятия</param>
    /// <param name="Title">Наименование мероприятия</param>
    /// <param name="StartAt"> Дата начала мероприятия</param>
    /// <param name="EndAt">Дата окончания мероприятия</param>
    /// <param name="AvailableSeats">Доступно мест для бронирования</param>
    /// <param name="TotalSeats">Всего мест для бронирования</param>
    /// <param name="Description">Описание мероприятия</param>
    public record EventDTO(Guid Id, string Title, DateTime StartAt, DateTime EndAt, int AvailableSeats, int TotalSeats, string? Description = null) : IEventDTO
    {
        /// <summary>
        /// Получение модели представления из доменной модели
        /// </summary>
        /// <param name="e"></param>
        /// <returns></returns>
        public static EventDTO GetModel(Event e)
        {
            return new EventDTO(e.Id, e.Title, e.StartAt, e.EndAt, e.AvailableSeats, e.TotalSeats, e.Description);
        }
    }
    /// <summary>
    /// DTO модель для создаваемого мероприятия
    /// </summary>
    /// <param name="Title">Наименование мероприятия</param>
    /// <param name="StartAt"> Дата начала мероприятия</param>
    /// <param name="EndAt">Дата окончания мероприятия</param>
    /// <param name="TotalSeats">Всего мест для бронирования</param>
    /// <param name="Description">Описание мероприятия</param>
    public record CreateEventDTO(string Title, DateTime StartAt, DateTime EndAt, int TotalSeats, string? Description = null) : IEventDTO;
    /// <summary>
    /// DTO модель для обновляемого мероприятия
    /// </summary>
    /// <param name="Title"></param>
    /// <param name="StartAt"></param>
    /// <param name="EndAt"></param>
    /// <param name="Description"></param>
    public record UpdateEventDTO(string Title, DateTime StartAt, DateTime EndAt, string? Description = null) : IEventDTO;

    /// <summary>
    /// Модель фильтрации мероприятий
    /// </summary>
    /// <param name="Title">Заголовок для фильтрации</param>
    /// <param name="From">Дата с для фильтрации</param>
    /// <param name="To">Дата по для фильтрации</param>
    /// <param name="Page">Номер страницы</param>
    /// <param name="PageSize">Кол-во элементов на странице</param>
    public record EventFilterDTO(string? Title = null, DateTime? From = null, DateTime? To = null, int Page = 1, int PageSize = 10);
}
