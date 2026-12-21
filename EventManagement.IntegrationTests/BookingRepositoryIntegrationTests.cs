
using EventManagement.Application.Abstractions.Persistence.Repositories;
using EventManagement.Application.Abstractions.Services;
using EventManagement.Domain.Entities;
using EventManagement.Infrastructure.Persistence;
using EventManagement.Infrastructure.Persistence.Repositories;
using EventManagement.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;


namespace EventManagement.IntegrationTests
{
    [Collection("Database")]
    public class BookingRepositoryIntegrationTests
    {
        DatabaseFixture _fixture;
        public BookingRepositoryIntegrationTests(DatabaseFixture fixture)
        {
            _fixture = fixture;

        }

        private CancellationToken ct => TestContext.Current.CancellationToken;
        private IAsyncBookingRepository Sut(AppDbContext context)
        {
            return new BookingRepository(context);
        }
        private async Task SeedBookingAsync(int count)
        {

            await using var ctx = await _fixture.CreateContextAsync();
            var eventId = Guid.NewGuid();
            var userId = Guid.NewGuid();
            ctx.Add(NewTestEvent(eventId, availableSeats: count, totalSeats: count));
            ctx.Add(NewTestUser(userId));

            ctx.AddRange(Enumerable.Range(1, count).Select(i => new Booking(eventId, userId)));
            await ctx.SaveChangesAsync(ct);
        }
        private static Event NewTestEvent(Guid? id = null, string? title = null, DateTime? start = null, DateTime? end = null, int availableSeats = 5, int totalSeats = 10, string? description = null)
        {
            var now = DateTime.UtcNow;
            return new Event(
                id ?? Guid.NewGuid(),
                title ?? "Новое тестовое мероприятие",
                start ?? now.AddMinutes(10),
                end ?? now.AddMinutes(20),
                totalSeats,
                availableSeats,
                description);
        }
        private static User NewTestUser(Guid? id = null, string? login = null, string? passwordHash = null, UserRole role = UserRole.Admin)
        {
            return new User(
                id ?? Guid.NewGuid(),
                string.IsNullOrEmpty(login) ? "login" : login,
                 string.IsNullOrEmpty(passwordHash) ? "passwordHash" : passwordHash,
                role);
        }

        [Fact]
        public async Task Add_BookingWithDuplicateId_ThrowsDbUpdateException()
        {
            //Arrange
            await _fixture.ResetDatabaseAsync();

            await using var context = await _fixture.CreateContextAsync();
            var eventId = Guid.NewGuid();
            var userId = Guid.NewGuid();
            context.Add(NewTestUser(userId));
            context.Add(NewTestEvent(eventId));
            context.Add(new Booking(eventId, BookingStatus.Pending, eventId, userId, DateTime.UtcNow));
            await context.SaveChangesAsync(ct);

            //Act & Assert
            await using var actContext = await _fixture.CreateContextAsync();
            Sut(actContext).Add(new Booking(eventId, BookingStatus.Pending, eventId, userId, DateTime.UtcNow));

            await Assert.ThrowsAsync<DbUpdateException>(() => actContext.SaveChangesAsync(ct));

        }
        [Fact]
        public async Task Add_BookingWhenEventNotExist_ThrowsDbUpdateException()
        {
            //Arrange
            await _fixture.ResetDatabaseAsync();

            var eventId = Guid.NewGuid();
            var userId = Guid.NewGuid();
            await using var arrangeContext = await _fixture.CreateContextAsync();

            arrangeContext.Add(NewTestUser(userId));

            //Act & Assert
            await using var actContext = await _fixture.CreateContextAsync();
            Sut(actContext).Add(new Booking(eventId, BookingStatus.Pending, eventId, userId, DateTime.UtcNow));

            await Assert.ThrowsAsync<DbUpdateException>(() => actContext.SaveChangesAsync(ct));

        }
        [Fact]
        public async Task Add_TwoBookingWithDifferentIds_PersistsBoth()
        {
            //Arrange
            await _fixture.ResetDatabaseAsync();

            var eventId = Guid.NewGuid();
            var userId = Guid.NewGuid();
            await using var arrangeContext = await _fixture.CreateContextAsync();
            arrangeContext.Add(NewTestUser(userId));
            arrangeContext.Add(NewTestEvent(eventId));
            arrangeContext.Add(new Booking(eventId, userId));
            await arrangeContext.SaveChangesAsync(ct);

            //Act
            await using var actContext = await _fixture.CreateContextAsync();
            Sut(actContext).Add(new Booking(eventId, userId));
            await actContext.SaveChangesAsync(ct);

            //Assert
            await using var verifyContext = await _fixture.CreateContextAsync();
            var bookings = await verifyContext.Bookings.ToListAsync(ct);
            Assert.Equal(2, bookings.Count);
        }



        [Fact]
        public async Task GetByIdAsync_WhenBookingExists_ReturnsBooking()
        {
            //Arrange
            await _fixture.ResetDatabaseAsync();
            var userId = Guid.NewGuid();
            var eventId = Guid.NewGuid();
            await using var arrangeContext = await _fixture.CreateContextAsync();
            arrangeContext.Add(NewTestUser(userId));
            arrangeContext.Add(NewTestEvent(eventId));
            var booking = new Booking(eventId, userId);
            arrangeContext.Add(booking);
            await arrangeContext.SaveChangesAsync(ct);

            //Act
            await using var actContext = await _fixture.CreateContextAsync();
            var result = await Sut(actContext).GetByIdAsync(booking.Id, ct);


            //Assert
            Assert.NotNull(result);
            Assert.Equal(booking.Id, result.Id);

        }

        [Fact]
        public async Task Remove_WhenBookingExists_ShouldRemoveAndReturnNull()
        {
            //Arrange
            await _fixture.ResetDatabaseAsync();
            var eventId = Guid.NewGuid();
            var userId = Guid.NewGuid();
            await using var arrangeContext = await _fixture.CreateContextAsync();
            arrangeContext.Add(NewTestUser(userId));
            arrangeContext.Add(NewTestEvent(eventId));
            var booking = new Booking(eventId, userId);
            arrangeContext.Add(booking);
            await arrangeContext.SaveChangesAsync(ct);

            //Act
            await using var actContext = await _fixture.CreateContextAsync();
            Sut(actContext).Remove(booking.Id);
            await actContext.SaveChangesAsync(ct);

            //Assert
            await using var verifyContext = await _fixture.CreateContextAsync();
            var evt = await verifyContext.Bookings.FindAsync([booking.Id], ct);
            Assert.Null(evt);
        }

        [Fact]
        public async Task GetByIdAsync_WhenBookingNotExists_ShouldReturnNull()
        {
            //Arrange
            await _fixture.ResetDatabaseAsync();
            var bookingId = Guid.NewGuid();

            //Act
            await using var actContext = await _fixture.CreateContextAsync();
            var result = await Sut(actContext).GetByIdAsync(bookingId, ct);

            //Assert
            Assert.Null(result);

        }

        [Fact]
        public async Task GetPendingAsync_WhenHavePending_ReturnOnlyPending()
        {
            // Arrange
            await _fixture.ResetDatabaseAsync();
            var now = DateTime.UtcNow;
            await using var arrangeContext = await _fixture.CreateContextAsync();

            var userId = Guid.NewGuid();
            var ecentId = Guid.NewGuid();
            arrangeContext.Add(NewTestUser(userId));
            arrangeContext.Add(NewTestEvent(ecentId));
            arrangeContext.AddRange([new Booking(ecentId, userId), new Booking(ecentId, userId), new Booking(ecentId, userId), new Booking(Guid.NewGuid(), BookingStatus.Confirmed, ecentId, userId, DateTime.UtcNow.AddMinutes(-5), DateTime.UtcNow)]);
            await arrangeContext.SaveChangesAsync(ct);



            // Act
            await using var actContext = await _fixture.CreateContextAsync();
            var result = await Sut(actContext).GetPendingAsync(ct);

            // Assert
            Assert.Equal(3, result.Count());
        }


        [Theory]
        [InlineData(1)]
        [InlineData(3)]
        [InlineData(6)]
        public async Task GetAllAsync_ReturnsExpectedCount(int count)
        {
            // Arrange
            await _fixture.ResetDatabaseAsync();
            await SeedBookingAsync(count);


            // Act
            await using var actCtx = await _fixture.CreateContextAsync();
            var result = await Sut(actCtx).GetAllAsync(ct);

            // Assert
            Assert.Equal(count, result.Count());
        }




        [Fact]
        public async Task IsExistAsync_WhenBookingExists_ReturnTrue()
        {
            // Arrange
            await _fixture.ResetDatabaseAsync();
            var eventId = Guid.NewGuid();
            var userId = Guid.NewGuid();

            await using var context = await _fixture.CreateContextAsync();
            context.Add(NewTestEvent(eventId));
            context.Add(NewTestUser(userId));

            var booking = new Booking(eventId, userId);
            context.Add(booking);
            await context.SaveChangesAsync(ct);
            // Act
            await using var actContext = await _fixture.CreateContextAsync();
            var result = await Sut(actContext).IsExistsAsync(booking.Id, ct);

            // Assert
            Assert.True(result);
        }



        [Fact]
        public async Task IsExistAsync_WhenBookingNotExists_ReturnFalse()
        {
            // Arrange
            await _fixture.ResetDatabaseAsync();
            var id = Guid.NewGuid();

            // Act
            await using var actContext = await _fixture.CreateContextAsync();
            var result = await Sut(actContext).IsExistsAsync(id, ct);

            // Assert
            Assert.False(result);
        }

        [Fact]
        public async Task GetCountActiveByUserId_ReturnsOnlyUserActiveBookingCount()
        {
            // Arrange
            await _fixture.ResetDatabaseAsync();
            var evt = NewTestEvent(totalSeats: 25, availableSeats: 25);
            var evtPast = NewTestEvent(start: DateTime.UtcNow.AddDays(-5), end: DateTime.UtcNow.AddDays(-5).AddHours(2), totalSeats: 25, availableSeats: 25);

            var user1Id = Guid.NewGuid();
            var user2Id = Guid.NewGuid();
            var user1 = NewTestUser(user1Id,"l1");
            var user2 = NewTestUser(user2Id,"l2");




            ///Пользователь 1
            ///Активные брони в Pending
            var b1u1 = new Booking(evt.Id, user1Id);
            var b2u1 = new Booking(evt.Id, user1Id);
            ///Активные брони в Confirmed
            var b3u1 = new Booking(Guid.NewGuid(), BookingStatus.Confirmed, evt.Id, user1Id, DateTime.UtcNow, DateTime.UtcNow);

            //Брони не в "активном" статусе
            var b4u1 = new Booking(Guid.NewGuid(), BookingStatus.Rejected, evt.Id, user1Id, DateTime.UtcNow, DateTime.UtcNow);
            var b5u1 = new Booking(Guid.NewGuid(), BookingStatus.Cancelled, evt.Id, user1Id, DateTime.UtcNow, DateTime.UtcNow);

            //Бронь прошедшего события
            var b6u1 = new Booking(Guid.NewGuid(), BookingStatus.Confirmed, evtPast.Id, user1Id, DateTime.UtcNow.AddDays(-6), DateTime.UtcNow.AddDays(-6));

            ///Пользователь 2
            ///Активные брони в Pending
            var b1u2 = new Booking(evt.Id, user2Id);
            var b2u2 = new Booking(evt.Id, user2Id);
            ///Активные брони в Confirmed
            var b3u2 = new Booking(Guid.NewGuid(), BookingStatus.Confirmed, evt.Id, user2Id, DateTime.UtcNow, DateTime.UtcNow);

            //Брони не в "активном" статусе
            var b4u2 = new Booking(Guid.NewGuid(), BookingStatus.Rejected, evt.Id, user2Id, DateTime.UtcNow, DateTime.UtcNow);
            var b5u2 = new Booking(Guid.NewGuid(), BookingStatus.Cancelled, evt.Id, user2Id, DateTime.UtcNow, DateTime.UtcNow);
            //Бронь прошедшего события
            var b6u2 = new Booking(Guid.NewGuid(), BookingStatus.Confirmed, evtPast.Id, user2Id, DateTime.UtcNow.AddDays(-6), DateTime.UtcNow.AddDays(-6));

            await using var arrangeContext = await _fixture.CreateContextAsync();

            arrangeContext.AddRange([evt, evtPast]);
            arrangeContext.AddRange([user1, user2]);
            arrangeContext.AddRange([b1u1, b2u1, b3u1, b4u1, b5u1, b6u1, b1u2, b2u2, b3u2, b4u2, b5u2, b6u2]);
            await arrangeContext.SaveChangesAsync(ct);
            // Act
            await using var actContext = await _fixture.CreateContextAsync();
            var result = await Sut(actContext).GetUserActiveBookingCount(user1Id, ct);

            // Assert
            Assert.Equal(3, result);
        }
    }
}
