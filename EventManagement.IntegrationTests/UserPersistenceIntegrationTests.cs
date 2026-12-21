
using EventManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace EventManagement.IntegrationTests
{
    [Collection("Database")]
    public class UserPersistenceIntegrationTests
    {
        DatabaseFixture _fixture;
        public UserPersistenceIntegrationTests(DatabaseFixture fixture)
        {
            _fixture = fixture;
        }
        private CancellationToken ct => TestContext.Current.CancellationToken;


        [Fact]
        public async Task GetWithInclude_UserWithBookings_ReturnsExpectedBookingsCount()
        {
            // Arrange
            await _fixture.ResetDatabaseAsync();
            var eventId = Guid.NewGuid();
            var userId = Guid.NewGuid();
            await using var arrangeContext = await _fixture.CreateContextAsync();
            arrangeContext.Add(new Event(eventId, "Новое событие", DateTime.UtcNow.AddMinutes(2), DateTime.UtcNow.AddMinutes(5), 10, 5, null));
            arrangeContext.Add(new User(userId, "login", "ph", UserRole.User));

            arrangeContext.Add(new Booking(eventId, userId));
            arrangeContext.Add(new Booking(eventId, userId));

            await arrangeContext.SaveChangesAsync(ct);


            // Act
            await using var actCtx = await _fixture.CreateContextAsync();
            var result = await actCtx.Users.Include(a => a.Bookings).FirstAsync(ct);

            // Assert
            Assert.NotNull(result.Bookings);
            Assert.Equal(2, result.Bookings.Count);

        }
        [Fact]
        public async Task Remove_UserWithBooking_ShouldDeleteBookingsCascade()
        {
            // Arrange
            await _fixture.ResetDatabaseAsync();
            var eventId = Guid.NewGuid();
            var userId = Guid.NewGuid();
            await using var arrangeContext = await _fixture.CreateContextAsync();
            arrangeContext.Add(new Event(eventId, "Новое событие", DateTime.UtcNow.AddMinutes(2), DateTime.UtcNow.AddMinutes(5), 10, 5, null));
            arrangeContext.Add(new User(userId, "login", "ph", UserRole.User));
            arrangeContext.Add(new Booking(eventId, userId));
            arrangeContext.Add(new Booking(eventId, userId));

            await arrangeContext.SaveChangesAsync(ct);


            // Act
            await using var actCtx = await _fixture.CreateContextAsync();
            actCtx.RemoveRange(actCtx.Users);
            await actCtx.SaveChangesAsync(ct);

            // Assert
            await using var verifyCtx = await _fixture.CreateContextAsync();
            var verifyData = await verifyCtx.Bookings.ToListAsync(ct);
            Assert.Empty(verifyData);

        }
        [Fact]
        public async Task AddUser_NotUniqueLogin_SholdThrowDbException()
        {
            // Arrange
            await _fixture.ResetDatabaseAsync();
            await using var arrangeContext = await _fixture.CreateContextAsync();
            arrangeContext.Add(new User("login", "ph", UserRole.User));

            await arrangeContext.SaveChangesAsync(ct);


            // Act
            await using var actCtx = await _fixture.CreateContextAsync();
            actCtx.Add(new User("login", "ph", UserRole.User));


            // Act && Assert

            await Assert.ThrowsAsync<DbUpdateException>(() => actCtx.SaveChangesAsync(ct));
        }
    }
}
