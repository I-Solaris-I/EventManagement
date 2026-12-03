using EventManagement.Domain.Entities;

namespace EventManagement.Application.DTOs
{
    /// <summary>
    /// DTO - модель бронирования
    /// </summary>
    /// <param name="Id">Идентификатор бронирования</param>
    /// <param name="EventId">Идентификатор мероприятия</param>
    /// <param name="Status">Статус бронирования</param>
    /// <param name="CreatedAt">Дата создания бронирования</param>
    /// <param name="ProcessedAt">Дата обработки бронирования</param>
    public record BookingDTO(Guid Id, Guid EventId, BookingStatus Status, DateTime CreatedAt, DateTime? ProcessedAt)
    {

        /// <summary>
        /// Получение модели представления из доменной модели
        /// </summary>
        /// <param name="e"></param>
        /// <returns></returns>
        public static BookingDTO GetModel(Booking e)
        {
            return new BookingDTO(e.Id, e.EventId, e.Status, e.CreatedAt, e.ProcessedAt);
        }

    }
}
