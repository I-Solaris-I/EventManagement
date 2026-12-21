using EventManagement.Application.Abstractions.Persistence.Repositories;
using EventManagement.Application.Abstractions.Services;

namespace EventManagement.WebApi.Services
{
    /// <summary>
    /// Сервис управления статусом бронирований мероприятий
    /// </summary>
    public class BookingBackgroundService : BackgroundService
    {
        private const int _delaySecInWhile = 1;
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<BookingBackgroundService> _logger;
        /// <summary>
        /// Конструктор <see cref="BookingBackgroundService"/>
        /// </summary>
        /// <param name="scopeFactory"></param>
        /// <param name="logger"></param>
        public BookingBackgroundService(IServiceScopeFactory scopeFactory, ILogger<BookingBackgroundService> logger)
        {
            _scopeFactory = scopeFactory;
            _logger = logger;
        }
        /// <summary>
        /// Метод запуска
        /// </summary>
        /// <param name="stoppingToken">токен остановки сервиса</param>
        /// <returns></returns>
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("{ServiceName} запущен в {StartTime}",
                nameof(BookingBackgroundService),
                DateTime.UtcNow);
            try
            {
                while (!stoppingToken.IsCancellationRequested)
                {
                    await ProcessBookingsAsync(stoppingToken);
                    await Task.Delay(TimeSpan.FromSeconds(_delaySecInWhile), stoppingToken);
                }
            }
            catch (OperationCanceledException)
            {
                //Нормальное завершение работы
            }
            finally
            {
                _logger.LogInformation($"{nameof(BookingBackgroundService)} остановлен");

            }
        }

        /// <summary>
        /// Обработка бронирований
        /// </summary>
        /// <param name="stoppingToken">Токен отмены</param>
        /// <returns></returns>
        private async Task ProcessBookingsAsync(CancellationToken stoppingToken)
        {

            await using var scope = _scopeFactory.CreateAsyncScope();

            var bookingService = scope.ServiceProvider.GetRequiredService<IBookingService>();

            await bookingService.ProcessPendingBookingsAsync(stoppingToken);
        }
    }
}