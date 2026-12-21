
using EventManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace EventManagement.IntegrationTests
{
    [Collection("Database")]
    public class EventPersistenceIntegrationTests
    {
        DatabaseFixture _fixture;
        public EventPersistenceIntegrationTests(DatabaseFixture fixture)
        {
            _fixture = fixture;
        }
        private CancellationToken ct => TestContext.Current.CancellationToken;


        [Fact]
        public async Task GetWithInclude_EventWithBookings_ReturnsExpectedBookingsCount()
        {
            // Arrange
            await _fixture.ResetDatabaseAsync();
            var eventId = Guid.NewGuid();
            var userId = Guid.NewGuid();
            await using var context = await _fixture.CreateContextAsync();
            context.Add(new Event(eventId, "Новое событие", DateTime.UtcNow.AddMinutes(2), DateTime.UtcNow.AddMinutes(5), 10, 5, null));
            context.Add(new User(userId, "login", "ph", UserRole.User));

            context.Add(new Booking(eventId, userId));
            context.Add(new Booking(eventId, userId));

            await context.SaveChangesAsync(ct);


            // Act
            await using var actCtx = await _fixture.CreateContextAsync();
            var result = await actCtx.Events.Include(a => a.Bookings).FirstAsync(ct);

            // Assert
            Assert.NotNull(result.Bookings);
            Assert.Equal(2, result.Bookings.Count);

        }
        [Fact]
        public async Task Remove_EventWithBooking_ShouldDeleteBookingsCascade()
        {
            // Arrange
            await _fixture.ResetDatabaseAsync();
            var eventId = Guid.NewGuid();
            var userId = Guid.NewGuid();
            await using var context = await _fixture.CreateContextAsync();
            context.Add(new Event(eventId, "Новое событие", DateTime.UtcNow.AddMinutes(2), DateTime.UtcNow.AddMinutes(5), 10, 5, null));
            context.Add(new User(userId,"login", "ph", UserRole.User));
            context.Add(new Booking(eventId, userId));
            context.Add(new Booking(eventId, userId));

            await context.SaveChangesAsync(ct);


            // Act
            await using var actCtx = await _fixture.CreateContextAsync();
            actCtx.RemoveRange(actCtx.Events);
            await actCtx.SaveChangesAsync(ct);

            // Assert
            await using var verifyCtx = await _fixture.CreateContextAsync();
            var verifyData = await verifyCtx.Bookings.ToListAsync(ct);
            Assert.Empty(verifyData);

        }
    }
}
