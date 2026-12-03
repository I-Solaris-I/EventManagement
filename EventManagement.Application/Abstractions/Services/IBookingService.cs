using EventManagement.Application.DTOs;

namespace EventManagement.Application.Abstractions.Services
{
    /// <summary>
    /// Интерфейс сервиса для работы с бронированиями
    /// </summary>
    public interface IBookingService
    {
        /// <summary>
        /// Создание новой брони мероприятия
        /// </summary>
        /// <param name="eventId">Идентификатор мероприятия</param>
        /// <param name="ct">Токен отмены</param>
        /// <returns></returns>
        Task<BookingDTO> CreateBookingAsync(Guid eventId, CancellationToken ct = default);
        /// <summary>
        /// Получить бронирование по идентификатору
        /// </summary>
        /// <param name="bookingId">Идентификатор брони</param>
        /// <param name="ct">Токен отмены</param>
        /// <returns></returns>
        Task<BookingDTO> GetBookingByIdAsync(Guid bookingId, CancellationToken ct = default);
        /// <summary>
        /// Обработка созданной брони
        /// </summary>
        /// <param name="bookingId">Идентификатор брони</param>
        /// <param name="ct">Токен отмены</param>
        /// <returns></returns>

        Task<BookingDTO> ProcessPendingBookingAsync(Guid bookingId, CancellationToken ct = default);

    }
}
