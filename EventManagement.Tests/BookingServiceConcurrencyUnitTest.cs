
using EventManagement.Application.Abstractions.Persistence.Repositories;
using EventManagement.Application.Abstractions.Services;
using EventManagement.Application.DTOs;
using EventManagement.Application.Services;
using EventManagement.Application.Validations;
using EventManagement.Domain.Exceptions;
using EventManagement.Infrastructure.Persistence;
using EventManagement.Infrastructure.Persistence.Repositories;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Moq;


namespace EventManagement.Tests
{
    public class BookingServiceConcurrencyUnitTest : IDisposable
    {
        private readonly IAsyncEventRepository _eventRepository;
        private readonly IEventService _eventService;
        private readonly IBookingService _bookingService;

        private readonly IServiceProvider _serviceProvider;
        private readonly IServiceScope _scope;

        public BookingServiceConcurrencyUnitTest()
        {

            var dbName = Guid.NewGuid().ToString();
            var services = new ServiceCollection();
            services.AddDbContext<AppDbContext>(options =>
                options.UseInMemoryDatabase(dbName));
            services.AddScoped<IEventService, EventService>();
            services.AddScoped<IBookingService, BookingService>();
            services.AddScoped<IAsyncBookingRepository, BookingRepository>();
            services.AddScoped<IAsyncEventRepository, EventRepository>();
            services.AddScoped<IUnitOfWork>(services => services.GetRequiredService<AppDbContext>());
            services.AddScoped<ILogger<BookingService>>(_ => new Mock<ILogger<BookingService>>().Object);
            services.AddScoped<ILogger<EventService>>(_ => new Mock<ILogger<EventService>>().Object);
            services.AddScoped<IValidator<CreateEventDTO>, CreateEventDTOValidation>();
            services.AddScoped<IValidator<UpdateEventDTO>, UpdateEventDTOValidation>();
            services.AddScoped<IValidator<EventFilterDTO>, EventFilterDTOValidation>();

            _serviceProvider = services.BuildServiceProvider();
            _scope = _serviceProvider.CreateScope();
            _eventService = _scope.ServiceProvider.GetRequiredService<IEventService>();
            _bookingService = _scope.ServiceProvider.GetRequiredService<IBookingService>();

            _eventRepository = _scope.ServiceProvider.GetRequiredService<IAsyncEventRepository>();
        }

        CancellationToken ct => TestContext.Current.CancellationToken;
        [Fact]
        public async Task CreateBookingAsync_TenConcurrentCallsForFiveSeats_FiveSucceedAndFiveFailWithNoSeats()
        {
            var seatsCount = 5;
            var bookingCount = 10;
            var eventId = await _eventService.CreateEventAsync(new CreateEventDTO("Новое мероприятие", DateTime.UtcNow.AddDays(5), DateTime.UtcNow.AddDays(6), seatsCount), TestContext.Current.CancellationToken);
            var userId = Guid.NewGuid();


            var tasks = Enumerable.Range(1, bookingCount).Select(elem => Task.Run(() => _bookingService.CreateBookingAsync(eventId, userId, ct), ct)).ToList();
            Task all = Task.WhenAll(tasks);
            try
            {
                await all;
            }
            catch
            {
                //Обработка исключений ниже
            }
            var exceptions = all.Exception?.InnerExceptions.ToList() ?? new List<Exception>();
            if (exceptions.Any(a => a is not EventNoAvailableSeatsException))
            {
                var unexpected = exceptions.Where(a => a is not EventNoAvailableSeatsException).ToList();
                throw new Xunit.Sdk.XunitException(
           $"Unexpected exceptions escaped Task.WhenAll: {string.Join(",", unexpected.Select(a => a.GetType()))}");
            }
            var cmlQty = tasks.Count(a => a.IsCompletedSuccessfully);
            var faultedQty = tasks.Count(a => a.IsFaulted);
            var exseptions = tasks.Where(a => a.IsFaulted).Select(a => a.Exception!.InnerException).ToList();
            Assert.Equal(bookingCount-seatsCount, cmlQty);
            Assert.Equal(0, (await _eventRepository.GetByIdAsync(eventId, ct))!.AvailableSeats);
            Assert.Equal(tasks.Count, cmlQty + faultedQty);
            Assert.All(exseptions, ex => Assert.IsType<EventNoAvailableSeatsException>(ex));
        }

        [Fact]
        public async Task CreateBookingAsync_WhenFiveConcurrentRequests_CreatesFiveUniqueBookings()
        {
            var seatsCount = 5;
            var bookingCount = 5;

            var eventId = await _eventService.CreateEventAsync(new CreateEventDTO("Новое мероприятие", DateTime.UtcNow.AddDays(5), DateTime.UtcNow.AddDays(6), seatsCount), TestContext.Current.CancellationToken);
            var userId = Guid.NewGuid();

            var tasks = Enumerable.Range(1, bookingCount).Select(elem => Task.Run(() => _bookingService.CreateBookingAsync(eventId, userId, ct), ct)).ToList();
            var all = Task.WhenAll(tasks);
            BookingDTO[] bookings = Array.Empty<BookingDTO>();
            try
            {
                bookings = await all;
            }
            catch
            {
                //Обработка исклбчений ниже    
            }
            var exceptions = all.Exception?.InnerExceptions.ToList() ?? new List<Exception>();
            if (exceptions.Any(a => a is not EventNoAvailableSeatsException))
            {
                var unexpected = exceptions.Where(a => a is not EventNoAvailableSeatsException).ToList();
                throw new Xunit.Sdk.XunitException(
           $"Unexpected exceptions escaped Task.WhenAll: {string.Join(",", unexpected.Select(a => a.GetType()))}");
            }

            var cmlQty = tasks.Count(a => a.IsCompletedSuccessfully);
            var ids = bookings.Select(a => a.Id).Distinct().ToHashSet();
            Assert.Equal(bookingCount, cmlQty);
            Assert.Equal(bookingCount, ids.Count);
        }

        public void Dispose()
        {
            _scope.Dispose();
        }
    }
}
