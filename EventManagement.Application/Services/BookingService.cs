using EventManagement.Application.Abstractions.Persistence.Repositories;
using EventManagement.Application.Abstractions.Services;
using EventManagement.Application.DTOs;
using EventManagement.Domain.Entities;
using EventManagement.Domain.Exceptions;
using Microsoft.Extensions.Logging;

namespace EventManagement.Application.Services
{
    /// <summary>
    /// Сервиc для работы с бронированиями
    /// </summary>
    public class BookingService : IBookingService
    {
        /// <summary>
        /// Максимальное количество активных бронирований на 1 пользователя
        /// </summary>
        public const int MAX_COUNT_ACTIVE_BY_USER = 10;
        private readonly static SemaphoreSlim _bookingSemaphore = new(1, 1);
        private readonly IAsyncBookingRepository _repositoryBooking;
        private readonly IAsyncEventRepository _repositoryEvent;
        private readonly IUnitOfWork _uow;
        private readonly ILogger<BookingService> _logger;
        /// <summary>
        /// Сервис создания брони мероприятий
        /// </summary>
        /// <param name="repositoryBooking">репозиторий бронирований</param>
        /// <param name="repositoryEvent">репозиторий мероприятий</param>
        /// <param name="logger">логгер</param>
        /// <param name="uow">единица работы</param>

        public BookingService(IAsyncBookingRepository repositoryBooking, IAsyncEventRepository repositoryEvent, IUnitOfWork uow, ILogger<BookingService> logger)
        {
            _logger = logger;
            _repositoryBooking = repositoryBooking;
            _repositoryEvent = repositoryEvent;
            _uow = uow;
        }
        /// <inheritdoc path="summary|param|returns"/>
        /// <exception cref="EventNotFoundException"></exception>
        /// <exception cref="UserBookingLimitException"></exception>
        /// <exception cref="EventNoAvailableSeatsException"></exception>
        public async Task<BookingDTO> CreateBookingAsync(Guid eventId, Guid userId, CancellationToken ct = default)
        {
            try
            {
                _logger.LogInformation($"Вызван метод {nameof(CreateBookingAsync)}");
                Booking booking;

                await _bookingSemaphore.WaitAsync(ct);
                try
                {
                    var evt = await _repositoryEvent.GetByIdAsync(eventId, ct);
                    if (evt == null) throw new EventNotFoundException(eventId);

                    var countActive = await _repositoryBooking.GetUserActiveBookingCount(userId, ct);

                    if (countActive >= MAX_COUNT_ACTIVE_BY_USER) throw new UserBookingLimitException(userId, MAX_COUNT_ACTIVE_BY_USER);
                    if (evt.StartAt <= DateTime.UtcNow) throw new EventAlreadyStartedException(eventId);
                    if (!evt.TryReserveSeats())
                        throw new EventNoAvailableSeatsException(eventId);
                    _repositoryEvent.Update(evt);
                    booking = new Booking(eventId, userId);
                    _repositoryBooking.Add(booking);
                    await _uow.SaveChangesAsync(ct);
                }
                finally
                {
                    _bookingSemaphore.Release();
                }

                _logger.LogInformation($"Создана бронь с Id {booking.Id}, статус: {booking.Status.ToString()}");
                return BookingDTO.GetModel(booking);

            }
            catch (OperationCanceledException) when (ct.IsCancellationRequested)
            {
                _logger.LogInformation($"Метод {nameof(CreateBookingAsync)} был отменён");
                throw;
            }

        }

        /// <inheritdoc path="summary|param|returns"/>
        /// <exception cref="BookingNotFoundException"></exception>
        public async Task<BookingDTO> GetBookingByIdAsync(Guid bookingId, Guid userId, CancellationToken ct = default)
        {
            try
            {
                _logger.LogInformation($"Вызван метод {nameof(GetBookingByIdAsync)}");

                var booking = await _repositoryBooking.GetByIdAsync(bookingId, ct);

                if (booking == null) throw new BookingNotFoundException(bookingId);

                _logger.LogInformation($"Получена бронь с Id {booking.Id}, статус: {booking.Status.ToString()}");

                return BookingDTO.GetModel(booking);

            }
            catch (OperationCanceledException) when (ct.IsCancellationRequested)
            {
                _logger.LogInformation($"Метод {nameof(GetBookingByIdAsync)} отменён");
                throw;
            }
        }


        /// <inheritdoc path="summary|param|returns"/>
        public async Task ProcessPendingBookingsAsync(CancellationToken ct = default)
        {
            try
            {
                var bookings = await _repositoryBooking.GetPendingAsync(ct);
                var tasks = bookings.Select(booking => ProcessPendingBookingAsync(booking.Id, ct));
                await Task.WhenAll(tasks);
            }
            catch (OperationCanceledException)
            {

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Исключение при обработке бронирований");

            }
        }



        private const int _delayApiSec = 2;


        /// <inheritdoc path="summary|param|returns"/>
        /// <exception cref="BookingNotFoundException"></exception>
        /// <exception cref="BookingInvalidStatusException"></exception>
        public async Task ProcessPendingBookingAsync(Guid bookingId, CancellationToken ct = default)
        {
            _logger.LogInformation("Бронь {BookingId}, начало обработки в {DateTime}", bookingId, DateTime.Now);

            await Task.Delay(TimeSpan.FromSeconds(_delayApiSec), ct);

            await _bookingSemaphore.WaitAsync(ct);
            Booking? booking = null;
            Event? evt = null;
            try
            {

                booking = await _repositoryBooking.GetByIdAsync(bookingId, ct) ?? throw new BookingNotFoundException(bookingId);
                if (booking.Status != BookingStatus.Pending) throw new BookingInvalidStatusException(bookingId, booking.Status, [BookingStatus.Pending]);

                evt = await _repositoryEvent.GetByIdAsync(booking.EventId, ct);
                if (evt == null)
                {
                    _logger.LogWarning("Мероприятие {EventId} не найдено, бронь {bookingId} будет отклонена", booking.EventId, booking.Id);
                    booking.Reject();
                    _repositoryBooking.Update(booking);
                }
                else if (evt.StartAt <= DateTime.UtcNow)
                {
                    _logger.LogWarning("Мероприятие {EventId} уже началось, бронь {bookingId} будет отклонена", booking.EventId, booking.Id);
                    booking.Reject();
                    _repositoryBooking.Update(booking);

                    evt.ReleaseSeats();
                    _repositoryEvent.Update(evt);


                }
                else
                {
                    booking.Confirm();
                    _repositoryBooking.Update(booking);

                }

                await _uow.SaveChangesAsync(ct);

                _logger.LogInformation("Cтатус брони {BookingId} для мероприятия {eventId} изменён на {Status}", bookingId, booking.EventId, booking!.Status);


            }
            catch (OperationCanceledException) when (ct.IsCancellationRequested)
            {

            }
            catch (BookingBusinessException)
            {
            }
            catch (Exception ex)
            {
                try
                {
                    booking = await _repositoryBooking.GetByIdAsync(bookingId, ct);
                    if (booking != null)
                    {
                        booking.Reject();
                        _repositoryBooking.Update(booking);


                        evt = await _repositoryEvent.GetByIdAsync(booking.EventId, ct);
                        if (evt != null)
                        {
                            evt.ReleaseSeats();
                            _repositoryEvent.Update(evt);

                        }
                    }
                    await _uow.SaveChangesAsync(ct);
                    _logger.LogError(ex, "Бронь {BookingId} для мероприятия {eventId} отклонена из-за ошибки", bookingId, evt!.Id);
                }
                catch (Exception ex2)
                {
                    _logger.LogError(ex2, "Ошибка отклонения брони {BookingId} после ошибки", bookingId);

                }
            }

            finally
            {
                _logger.LogInformation("Бронь {BookingId}, окончание обработки в {DateTime}", bookingId, DateTime.Now);

                _bookingSemaphore.Release();
            }
        }
        /// <inheritdoc path="summary|param|returns"/>
        /// <exception cref="BookingNotFoundException"></exception>
        /// <exception cref="BookingPermissionDeniedException"></exception>
        /// <exception cref="BookingInvalidStatusException"></exception>

        public async Task CancelBookingAsync(Guid bookingId, Guid userId, bool isAdmin, CancellationToken ct = default)
        {

            var booking = await _repositoryBooking.GetByIdAsync(bookingId, ct);
            if (booking == null) throw new BookingNotFoundException(bookingId);
            if (booking.UserId != userId && !isAdmin) throw new BookingPermissionDeniedException(booking.Id);
            await _bookingSemaphore.WaitAsync(ct);
            try
            {
                if (booking.Status != BookingStatus.Confirmed) throw new BookingInvalidStatusException(booking.Id, booking.Status, [BookingStatus.Confirmed]);
                booking.Cancel();
                _repositoryBooking.Update(booking);
                await _uow.SaveChangesAsync(ct);
            }
            finally
            {
                _bookingSemaphore.Release();
            }
        }
    }
}
