
using EventManagement.Domain.Entities;

namespace EventManagement.Tests
{
    /// <summary>
    /// Тесты сущности бронирования
    /// </summary>
    public class BookingUnitTests
    {
        [Fact]
        public void BookingConstructor_EventId_ShouldReturnNewBookingInPending()
        {
            //Arrange
            var eventId = Guid.NewGuid();
            var userId = Guid.NewGuid();
            //Act
            var booking = new Booking(eventId, userId);
            //Assert
            Assert.NotNull(booking);
            Assert.Equal(BookingStatus.Pending, booking.Status);
        }

        [Fact]
        public void BookingConstructor_EventId_ShouldNotHaveProcessedAt()
        {
            //Arrange
            var eventId = Guid.NewGuid();
            var userId = Guid.NewGuid();
            //Act
            var booking = new Booking(eventId, userId);
            //Assert
            Assert.NotNull(booking);
            Assert.Null(booking.ProcessedAt);
        }

        [Fact]
        public void Confirm_PendingBooking_ShouldHaveProcessedAt()
        {
            //Arrange
            var eventId = Guid.NewGuid();
            var userId = Guid.NewGuid();

            var evt = new Booking(eventId, userId);
            //Act
            evt.Confirm();
            //Assert
            Assert.NotNull(evt.ProcessedAt);
        }
        [Fact]
        public void Confirm_PendingBooking_ShoulBeConfirmed()
        {
            //Arrange
            var eventId = Guid.NewGuid();
            var booking = new Booking(eventId, Guid.NewGuid());
            //Act
            booking.Confirm();
            //Assert
            Assert.Equal(BookingStatus.Confirmed, booking.Status);
        }
        [Fact]
        public void Reject_PendingBooking_ShouldHaveProcessedAt()
        {
            //Arrange
            var eventId = Guid.NewGuid();
            var booking = new Booking(eventId, Guid.NewGuid());
            //Act
            booking.Reject();
            //Assert
            Assert.NotNull(booking.ProcessedAt);
        }
        [Fact]
        public void Reject_PendingBooking_ShouldBeRejected()
        {
            //Arrange
            var eventId = Guid.NewGuid();
            var userId = Guid.NewGuid();
            var booking = new Booking(eventId, userId);
            //Act
            booking.Reject();
            //Assert
            Assert.Equal(BookingStatus.Rejected, booking.Status);
        }
        [Fact]
        public void BookingFullContructor_ProcessedAtAndPending_ShouldThrowArgumentException()
        {
            //Arrange
            var bookingId = Guid.NewGuid();
            var utcNow = DateTime.UtcNow;
            var eventId = Guid.NewGuid();
            var userId = Guid.NewGuid();
            var createdAt = utcNow.AddMinutes(-1);
            var processedAt = utcNow;
            var status = BookingStatus.Pending;
            //Act 
            var ex = Assert.Throws<ArgumentException>(() => new Booking(bookingId, status, eventId, userId, createdAt, processedAt));
            //Assert
            Assert.Equal("status", ex.ParamName);
        }

        [Fact]
        public void BookingFullContructor_ProcessedAtLessThanCreatedAt_ShouldThrowArgumentException()
        {
            //Arrange
            var bookingId = Guid.NewGuid();
            var utcNow = DateTime.UtcNow;
            var eventId = Guid.NewGuid();
            var createdAt = utcNow;
            var processedAt = utcNow.AddMinutes(-1);
            var status = BookingStatus.Confirmed;
            var userId = Guid.NewGuid();
            //Act  
            var ex = Assert.Throws<ArgumentException>(() => new Booking(bookingId, status, eventId, userId, createdAt, processedAt));
            //Assert
            Assert.Equal("processedAt", ex.ParamName);
        }

        [Fact]
        public void BookingFullContructor_AllField_ShouldNotHaveEmptyOrNull()
        {
            //Arrange
            var bookingId = Guid.NewGuid();
            var utcNow = DateTime.UtcNow;
            var eventId = Guid.NewGuid();
            var userId = Guid.NewGuid();
            var createdAt = utcNow;
            var processedAt = utcNow.AddMinutes(1);
            var status = BookingStatus.Confirmed;
            //Act  
            var booking = new Booking(bookingId, status, eventId, userId, createdAt, processedAt);
            //Assert
            Assert.NotEqual(Guid.Empty, booking.EventId);
            Assert.NotEqual(Guid.Empty, booking.Id);
            Assert.NotEqual(DateTime.MinValue, booking.CreatedAt);
            Assert.Equal(status, booking.Status);
            Assert.NotNull(booking.ProcessedAt);

        }
        [Fact]
        public void Cancel_Booking_ShouldHaveCancelledStatus()
        {
            //Arrange
            var eventId = Guid.NewGuid();
            var userId = Guid.NewGuid();

            var booking = new Booking(eventId, userId);
            //Act
            booking.Cancel();
            //Assert
            Assert.Equal(BookingStatus.Cancelled, booking.Status);
        }
    }
}
