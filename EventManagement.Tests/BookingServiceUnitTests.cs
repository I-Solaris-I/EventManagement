using EventManagement.Application.Abstractions.Persistence.Repositories;
using EventManagement.Application.Services;
using EventManagement.Domain.Entities;
using EventManagement.Domain.Exceptions;
using Microsoft.Extensions.Logging;
using Moq;

namespace EventManagement.Tests
{
    /// <summary>
    /// Тесты сервиса бронирования мероприятий
    /// </summary>
    public class BookingServiceUnitTests
    {
        private readonly Mock<IAsyncBookingRepository> _repositoryBookingMock;
        private readonly Mock<IAsyncEventRepository> _repositoryEventMock;
        private readonly Mock<ILogger<BookingService>> _loggerMock;
        private readonly Mock<IUnitOfWork> _unitOfWorkMock;

        private readonly List<Booking> _allBookings =
        [
            new Booking(
                Guid.Parse("26c5f628-4444-2222-b106-337aaa7c7114"),
                BookingStatus.Pending,
                Guid.Parse("26c5f628-ba61-4281-b106-d473da7c7114"),
                Guid.Parse("26c5f628-ba61-4281-b106-d473da7c7113"),
                 DateTime.UtcNow.AddMinutes(-1) ,
                default
            ),
             new Booking(
                Guid.Parse("d355aeaf-bc20-4281-b106-d473da7c7114"),
                BookingStatus.Pending,
                Guid.Parse("c9cfdfd8-e38d-4e0f-bcf2-bb20e6c632c0"),
                Guid.Parse("26c5f628-ba61-4281-b106-d473da7c7113"),
                DateTime.UtcNow.AddMinutes(-1.5),
                default
            ),

        ];
        private readonly List<Event> _allEvents =
        [
        new Event(
               Guid.Parse("26c5f628-ba61-4281-b106-d473da7c7114"),
                "Illum eum beatae et.",
                DateTime.UtcNow.AddMinutes(50),
                 DateTime.UtcNow.AddMinutes(70),
                10,
                10,
                "Saepe alias rerum repellendus exercitationem ipsam suscipit"
            ),
            new Event(
                Guid.Parse("c9cfdfd8-e38d-4e0f-bcf2-bb20e6c632c0"),
                "PastEvent",
                DateTime.Parse("2025-03-20T10:32:36.6775856+03:00"),
                DateTime.Parse("2025-03-20T22:32:36.6775856+03:00"),
                10,
                10,
                null
            ),
            ];

        public BookingServiceUnitTests()
        {
            _unitOfWorkMock = new Mock<IUnitOfWork>();
            _repositoryBookingMock = new Mock<IAsyncBookingRepository>();
            _repositoryEventMock = new Mock<IAsyncEventRepository>();
            _loggerMock = new Mock<ILogger<BookingService>>();
            _repositoryBookingMock.Setup(a => a.GetAllAsync(It.IsAny<CancellationToken>())).ReturnsAsync(_allBookings);
            _repositoryEventMock.Setup(a => a.GetAllAsync(It.IsAny<CancellationToken>())).ReturnsAsync(_allEvents);
        }

        CancellationToken ct => TestContext.Current.CancellationToken;
        private BookingService Sut(IAsyncBookingRepository? bookingRepository = null, IAsyncEventRepository? eventRepository = null, IUnitOfWork? uow = null, ILogger<BookingService>? logger = null)
        {
            return new BookingService(
                bookingRepository ?? _repositoryBookingMock.Object,
                eventRepository ?? _repositoryEventMock.Object,
                uow ?? _unitOfWorkMock.Object,
                logger ?? _loggerMock.Object);
        }
        [Fact]
        public async Task CreateBookingAsync_ExistingEventId_ShouldReturnBookingInPending()
        {
            //Arrange
            var testGuid = _allEvents[0].Id;
            _repositoryEventMock.Setup(a => a.GetByIdAsync(testGuid, It.IsAny<CancellationToken>())).ReturnsAsync(_allEvents[0]);

            var bookingService = Sut();
            //Act
            var result = await bookingService.CreateBookingAsync(testGuid, Guid.NewGuid(), ct);

            //Assert
            Assert.NotNull(result);
            Assert.NotEqual(BookingStatus.Rejected, result.Status);
            Assert.NotEqual(BookingStatus.Confirmed, result.Status);

            Assert.Equal(BookingStatus.Pending, result.Status);
        }


        [Fact]
        public async Task CreateBookingAsync_DuplicateEventId_ShouldReturnBookingWithDifferentId()
        {
            //Arrange
            var testGuid = _allEvents[0].Id;
            _repositoryEventMock.Setup(a => a.GetByIdAsync(testGuid, It.IsAny<CancellationToken>())).ReturnsAsync(_allEvents[0]);

            var bookingService = Sut();
            //Act
            var result1 = await bookingService.CreateBookingAsync(testGuid, Guid.NewGuid(), ct);
            var result2 = await bookingService.CreateBookingAsync(testGuid, Guid.NewGuid(), ct);
            var result3 = await bookingService.CreateBookingAsync(testGuid, Guid.NewGuid(), ct);

            //Assert
            Assert.NotEqual(result1.Id, result2.Id);
            Assert.NotEqual(result2.Id, result3.Id);
            Assert.NotEqual(result1.Id, result3.Id);

        }
        [Fact]
        public async Task CreateBookingAsync_NotExistentEventId_ShouldThrowEventNotFoundException()
        {
            //Arrange
            var testGuid = Guid.NewGuid();
            _repositoryEventMock.Setup(a => a.GetByIdAsync(testGuid, It.IsAny<CancellationToken>())).ReturnsAsync((Event?)null);
            var bookingService = Sut();

            //Act && Assert
            await Assert.ThrowsAsync<EventNotFoundException>(() => bookingService.CreateBookingAsync(testGuid, Guid.NewGuid(), ct));

        }

        [Fact]
        public async Task CreateBookingAsync_StartEventDateLessThanUtcNow_ShouldThrowEventAlreadyStartedException()
        {
            //Arrange
            var eventId = _allEvents[1].Id;
            _repositoryEventMock.Setup(a => a.GetByIdAsync(eventId, It.IsAny<CancellationToken>())).ReturnsAsync(_allEvents[1]);

            var bookingService = Sut();

            //Act && Assert
            await Assert.ThrowsAsync<EventAlreadyStartedException>(() => bookingService.CreateBookingAsync(eventId, Guid.NewGuid(), ct));
            _unitOfWorkMock.Verify(u => u.SaveChangesAsync(ct), Times.Never);

        }

        [Fact]
        public async Task CreateBookingAsync_UserBookingOverLimit_ShouldThrowUserBookingLimitException()
        {
            //Arrange
            var eventId = _allEvents[0].Id;
            var userId = Guid.NewGuid();
            _repositoryEventMock.Setup(a => a.GetByIdAsync(eventId, It.IsAny<CancellationToken>())).ReturnsAsync(_allEvents[0]);
            _repositoryBookingMock.Setup(a => a.GetUserActiveBookingCount(userId, It.IsAny<CancellationToken>())).ReturnsAsync(BookingService.MAX_COUNT_ACTIVE_BY_USER + 1);
            var bookingService = Sut();

            //Act && Assert
            await Assert.ThrowsAsync<UserBookingLimitException>(() => bookingService.CreateBookingAsync(eventId, userId, ct));
            _unitOfWorkMock.Verify(u => u.SaveChangesAsync(ct), Times.Never);

        }


        [Fact]
        public async Task CreateBookingAsync_WhenSeatsAvailable_DecreasesAvailableSeatsByOne()
        {
            // Arrange
            var evt = new Event(
                Guid.NewGuid(), "Концерт",
                DateTime.UtcNow.AddDays(1),
                DateTime.UtcNow.AddDays(2),
                totalSeats: 5,
                availableSeats: 5);

            _repositoryEventMock.Setup(x => x.GetByIdAsync(evt.Id, It.IsAny<CancellationToken>())).ReturnsAsync(evt);

            var bookingService = Sut();
            // Act
            var dto = await bookingService.CreateBookingAsync(evt.Id, Guid.NewGuid(), ct);

            // Assert
            Assert.Equal(4, evt.AvailableSeats);
            _repositoryBookingMock.Verify(x => x.Add(It.IsAny<Booking>()), Times.Once);
        }

        [Fact]
        public async Task CreateBookingAsync_WhenSeatsAvailable_ShouldCreateBookingSuccessfully()
        {
            // Arrange
            var evt = new Event(
                Guid.NewGuid(), "Концерт",
                DateTime.UtcNow.AddDays(1),
                DateTime.UtcNow.AddDays(2),
                totalSeats: 5,
                availableSeats: 5);

            _repositoryEventMock.Setup(x => x.GetByIdAsync(evt.Id, It.IsAny<CancellationToken>())).ReturnsAsync(evt);

            var bookingService = Sut();
            // Act
            var dto = await bookingService.CreateBookingAsync(evt.Id, Guid.NewGuid(), ct);

            // Assert
            Assert.Equal(4, evt.AvailableSeats);
            _repositoryBookingMock.Verify(x => x.Add(It.IsAny<Booking>()), Times.Once);
        }

        [Fact]
        public async Task CreateBookingAsync_NoAvailableSeats_ShouldThrowEventNoAvailableSeatsException()
        {
            //Arrange

            var evt = new Event(
             Guid.NewGuid(), "Концерт",
             DateTime.UtcNow.AddDays(1),
             DateTime.UtcNow.AddDays(2),
             totalSeats: 5,
             availableSeats: 0);

            _repositoryEventMock.Setup(x => x.GetByIdAsync(evt.Id, It.IsAny<CancellationToken>())).ReturnsAsync(evt);
            var bookingService = Sut();

            //Act && Assert
            await Assert.ThrowsAsync<EventNoAvailableSeatsException>(() => bookingService.CreateBookingAsync(evt.Id, Guid.NewGuid(), ct));

        }

        [Fact]
        public async Task GetBookingByIdAsync_ExistingId_ShouldReturnBooking()
        {
            //Arrange
            var bookingId = _allBookings[0].Id;
            var userId = _allBookings[0].UserId!.Value;
            _repositoryBookingMock.Setup(a => a.GetByIdAsync(bookingId, It.IsAny<CancellationToken>())).ReturnsAsync(_allBookings[0]);

            var bookingService = Sut();

            //Act 
            var result = await bookingService.GetBookingByIdAsync(bookingId, userId, ct);
            // Assert
            Assert.NotNull(result);
            _repositoryBookingMock.Verify(a => a.GetByIdAsync(bookingId, It.IsAny<CancellationToken>()), Times.Once());

        }

        [Fact]
        public async Task ProcessPendingBookingAsync_WhenBookingNotFound_ShouldNotProcessed()
        {
            // Arrange
            var bookingId = Guid.NewGuid();

            _repositoryBookingMock
                .Setup(x => x.GetByIdAsync(bookingId, It.IsAny<CancellationToken>()))
                .ReturnsAsync((Booking?)null);
            var bookingService = Sut();

            // Act
            await bookingService.ProcessPendingBookingAsync(bookingId, ct);
            // Assert
            _repositoryBookingMock.Verify(a => a.Update(It.IsAny<Booking>()), Times.Never);
            _unitOfWorkMock.Verify(a => a.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never());
        }

        [Fact]
        public async Task ProcessPendingBookingAsync_WhenBookingIsNotPending_ShouldNotProcessed()
        {
            // Arrange
            var bookingId = Guid.NewGuid();

            var booking = new Booking(
                bookingId,
                BookingStatus.Rejected,
                Guid.NewGuid(),
                Guid.NewGuid(),
                DateTime.UtcNow,
                null);
            var currentStatus = booking.Status;
            var startStatus = booking.Status;
            _repositoryBookingMock
                .Setup(x => x.GetByIdAsync(bookingId, It.IsAny<CancellationToken>()))
                .ReturnsAsync(booking);
            var bookingService = Sut();

            // Act 
            await bookingService.ProcessPendingBookingAsync(bookingId, ct);
            //Assert
            Assert.Equal(currentStatus, booking.Status);
            _repositoryBookingMock.Verify(a => a.Update(It.IsAny<Booking>()), Times.Never);
            _unitOfWorkMock.Verify(a => a.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never());
        }

        [Fact]
        public async Task ProcessPendingBookingAsync_WhenEventNotFound_ShouldRejectBooking()
        {
            // Arrange
            var bookingId = Guid.NewGuid();
            var eventId = Guid.NewGuid();
            var userId = Guid.NewGuid();

            var booking = new Booking(
                bookingId,
                BookingStatus.Pending,
                eventId,
                userId,
                DateTime.UtcNow,
                null);


            _repositoryBookingMock
                .Setup(x => x.GetByIdAsync(bookingId, It.IsAny<CancellationToken>()))
                .ReturnsAsync(booking);

            _repositoryEventMock
                .Setup(x => x.GetByIdAsync(eventId, It.IsAny<CancellationToken>()))
                .ReturnsAsync((Event?)null);


            var bookingService = Sut();

            // Act
            await bookingService.ProcessPendingBookingAsync(bookingId, ct);

            // Assert
            _repositoryBookingMock.Verify(a => a.Update(It.IsAny<Booking>()), Times.Once);
            _unitOfWorkMock.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);

        }

        [Fact]
        public async Task ProcessPendingBookingAsync_WhenEventAlreadyStarted_ShouldRejectBooking()
        {
            // Arrange
            var bookingId = Guid.NewGuid();
            var eventId = Guid.NewGuid();
            var userId = Guid.NewGuid();

            var booking = new Booking(
                bookingId,
                BookingStatus.Pending,
                eventId,
                userId,
                DateTime.UtcNow,
                null);

            var evt = new Event(eventId, "Название", DateTime.UtcNow.AddMinutes(-10), DateTime.UtcNow.AddMinutes(-5), 5, 4);


            _repositoryBookingMock
                .Setup(x => x.GetByIdAsync(bookingId, It.IsAny<CancellationToken>()))
                .ReturnsAsync(booking);

            _repositoryEventMock
                .Setup(x => x.GetByIdAsync(eventId, It.IsAny<CancellationToken>()))
                .ReturnsAsync(evt);



            var bookingService = Sut();

            // Act
            await bookingService.ProcessPendingBookingAsync(bookingId, ct);

            // Assert
            Assert.Equal(BookingStatus.Rejected, booking.Status);
            _repositoryEventMock.Verify(r => r.Update(evt), Times.Once);
            _repositoryBookingMock.Verify(r => r.Update(booking), Times.Once);

            _unitOfWorkMock.Verify(r => r.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);

        }

        [Fact]
        public async Task ProcessPendingBookingAsync_WhenEventHasNotStarted_ShouldConfirmBooking()
        {
            // Arrange
            var bookingId = Guid.NewGuid();
            var eventId = Guid.NewGuid();
            var userId = Guid.NewGuid();


            var booking = new Booking(
                bookingId,
                BookingStatus.Pending,
                eventId,
                userId,
                DateTime.UtcNow,
                null);

            var evt = new Event(eventId, "Название", DateTime.UtcNow.AddHours(1), DateTime.UtcNow.AddHours(2), 5, 5);



            _repositoryBookingMock
                .Setup(x => x.GetByIdAsync(bookingId, It.IsAny<CancellationToken>()))
                .ReturnsAsync(booking);

            _repositoryEventMock
                .Setup(x => x.GetByIdAsync(eventId, It.IsAny<CancellationToken>()))
                .ReturnsAsync(evt);



            var bookingService = Sut();

            // Act
            await bookingService.ProcessPendingBookingAsync(bookingId, ct);

            // Assert
            Assert.Equal(BookingStatus.Confirmed, booking.Status);

            _repositoryBookingMock.Verify(r => r.Update(booking), Times.Once);
            _repositoryEventMock.Verify(r => r.Update(evt), Times.Never);
            _unitOfWorkMock.Verify(r => r.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task ProcessPendingBookingAsync_WhenEventPassed_RejectsBookingAndReleasesSeat()
        {
            //Arrange

            var evt = new Event(
             Guid.NewGuid(), "Концерт",
             DateTime.UtcNow.AddDays(-2),
             DateTime.UtcNow.AddDays(-1.5),
             totalSeats: 5,
             availableSeats: 1);

            var booking = new Booking(Guid.NewGuid(), BookingStatus.Pending, evt.Id, Guid.NewGuid(), DateTime.UtcNow);

            _repositoryEventMock.Setup(x => x.GetByIdAsync(evt.Id, It.IsAny<CancellationToken>())).ReturnsAsync(evt);
            _repositoryBookingMock.Setup(x => x.GetByIdAsync(booking.Id, It.IsAny<CancellationToken>())).ReturnsAsync(booking);

            var bookingService = Sut();


            //Act
            await bookingService.ProcessPendingBookingAsync(booking.Id, ct);

            // Assert
            Assert.Equal(BookingStatus.Rejected, booking.Status);

            Assert.Equal(2, evt.AvailableSeats);
        }

        [Fact]
        public async Task CancelBookingAsync_ValidConfirmedBooking_CancelsAndSaves()
        {
            // Arrange
            var evt = _allEvents[0];
            var booking = new Booking(Guid.NewGuid(), BookingStatus.Confirmed, evt.Id, Guid.NewGuid(), DateTime.UtcNow, DateTime.UtcNow);

            _repositoryBookingMock
               .Setup(r => r.GetByIdAsync(booking.Id, It.IsAny<CancellationToken>()))
               .ReturnsAsync(booking);
            // Act
            await Sut().CancelBookingAsync(booking.Id, booking.UserId!.Value, isAdmin: false, ct);

            // Assert
            Assert.Equal(BookingStatus.Cancelled, booking.Status);
            _repositoryBookingMock.Verify(r => r.Update(booking), Times.Once);
            _unitOfWorkMock.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task CancelBookingAsync_AdminCanCancelAnotherUsersBooking()
        {
            // Arrange
            var evt = _allEvents[0];
            var booking = new Booking(Guid.NewGuid(), BookingStatus.Confirmed, evt.Id, Guid.NewGuid(), DateTime.UtcNow, DateTime.UtcNow);
            _repositoryBookingMock
        .Setup(r => r.GetByIdAsync(booking.Id, It.IsAny<CancellationToken>()))
        .ReturnsAsync(booking);

            var adminId = Guid.NewGuid();

            // Act
            await Sut().CancelBookingAsync(booking.Id, adminId, isAdmin: true, ct);

            // Assert
            Assert.Equal(BookingStatus.Cancelled, booking.Status);
            _repositoryBookingMock.Verify(r => r.Update(booking), Times.Once);
            _unitOfWorkMock.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task CancelBookingAsync_BookingNotFound_ThrowsBookingNotFoundException()
        {
            // Arrange
            var evt = _allEvents[0];
            var booking = new Booking(Guid.NewGuid(), BookingStatus.Confirmed, evt.Id, Guid.NewGuid(), DateTime.UtcNow, DateTime.UtcNow);

            _repositoryBookingMock
       .Setup(r => r.GetByIdAsync(booking.Id, It.IsAny<CancellationToken>()))
       .ReturnsAsync((Booking?)null);

            // Act && Assert
            await Assert.ThrowsAsync<BookingNotFoundException>(() => Sut().CancelBookingAsync(booking.Id, Guid.NewGuid(), isAdmin: false, ct));

            _repositoryBookingMock.Verify(r => r.Update(It.IsAny<Booking>()), Times.Never);
            _unitOfWorkMock.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
        }
        [Fact]
        public async Task CancelBookingAsync_NotOwnerAndNotAdmin_ThrowsBookingPermissionDeniedException()
        {
            // Arrange
            // Arrange
            var evt = _allEvents[0];
            var user1Id = Guid.NewGuid();
            var user2Id = Guid.NewGuid();
            var booking = new Booking(Guid.NewGuid(), BookingStatus.Confirmed, evt.Id, user1Id, DateTime.UtcNow, DateTime.UtcNow);
            _repositoryBookingMock
        .Setup(r => r.GetByIdAsync(booking.Id, It.IsAny<CancellationToken>()))
        .ReturnsAsync(booking);

            // Act&& Assert
            await Assert.ThrowsAsync<BookingPermissionDeniedException>(() => Sut().CancelBookingAsync(booking.Id, user2Id, false, ct));

            Assert.Equal(BookingStatus.Confirmed, booking.Status);
            _repositoryBookingMock.Verify(r => r.Update(It.IsAny<Booking>()), Times.Never);
            _unitOfWorkMock.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
        }


        [Theory]
        [InlineData(BookingStatus.Rejected)]
        [InlineData(BookingStatus.Pending)]
        [InlineData(BookingStatus.Cancelled)]
        public async Task CancelBookingAsync_NonConfirmedStatus_ThrowsBookingInvalidStatusException(BookingStatus status)
        {
            // Arrange
            var evt = _allEvents[0];
            var booking = new Booking(Guid.NewGuid(), status, evt.Id, Guid.NewGuid(), DateTime.UtcNow, status != BookingStatus.Pending ? DateTime.UtcNow : null);
            var startStatus = booking.Status;
            _repositoryBookingMock
       .Setup(r => r.GetByIdAsync(booking.Id, It.IsAny<CancellationToken>()))
       .ReturnsAsync(booking);

            // Act && Assert
            await Assert.ThrowsAsync<BookingInvalidStatusException>(() => Sut().CancelBookingAsync(booking.Id, booking.UserId!.Value, isAdmin: false, ct));

            Assert.Equal(startStatus, booking.Status);
            _repositoryBookingMock.Verify(r => r.Update(It.IsAny<Booking>()), Times.Never);
            _unitOfWorkMock.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
        }

    }
}
