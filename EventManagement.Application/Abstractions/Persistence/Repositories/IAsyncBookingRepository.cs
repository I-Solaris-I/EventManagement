using EventManagement.Domain.Entities;

namespace EventManagement.Application.Abstractions.Persistence.Repositories
{
    /// <summary>
    /// Асинхронный интерфейс репозитория бронирований
    /// </summary>
    public interface IAsyncBookingRepository : IAsyncRepository<Booking>
    {
        /// <summary>
        /// Получить все Pending-бронирования
        /// </summary>
        /// <param name="ct">Токен отмены</param>
        /// <returns></returns>
        Task<IEnumerable<Booking>> GetPendingAsync(CancellationToken ct = default);
    }

}
