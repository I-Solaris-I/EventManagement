using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EventManagement.IntegrationTests
{
    [Collection("Database")]
    public class DatabaseMigrationTests
    {
        private readonly DatabaseFixture _fixture;
        private CancellationToken ct => TestContext.Current.CancellationToken;

        public DatabaseMigrationTests(DatabaseFixture fixture)
        {
            _fixture = fixture;
        }
        [Fact]
        public async Task Migrations_AreApplied_NoPending()
        {
            ///Assert
            await using var ctx = await _fixture.CreateContextAsync();

            ///Act
            await using var verifyContext = await _fixture.CreateContextAsync();
            var applied = (await ctx.Database.GetAppliedMigrationsAsync(ct)).ToList();
            var pending = (await ctx.Database.GetPendingMigrationsAsync(ct)).ToList();
            //Arange
            Assert.Empty(pending);
            Assert.NotEmpty(applied);
        }
        [Fact]
        public async Task EventsTable_MustExist()
        {
            ///Assert
            await using var ctx = await _fixture.CreateContextAsync();

            ///Act
            var result = await ctx.Database.SqlQueryRaw<bool>(
                """
                SELECT EXISTS (
                    SELECT 1 FROM information_schema.tables 
                    WHERE table_schema = 'public' 
                    AND table_name = 'events'
                ) AS "Value"
                """
                ).SingleAsync(ct);
            // Assert
            Assert.True(result);
        }
        [Fact]
        public async Task UsersTable_MustExist()
        {
            ///Assert
            await using var ctx = await _fixture.CreateContextAsync();

            ///Act
            var result = await ctx.Database.SqlQueryRaw<bool>(
                """
                SELECT EXISTS (
                    SELECT 1 FROM information_schema.tables 
                    WHERE table_schema = 'public' 
                    AND table_name = 'users'
                ) AS "Value"
                """
                ).SingleAsync(ct);
            // Assert
            Assert.True(result);
        }
        [Fact]
        public async Task BookingsTable_MustExist()
        {
            ///Assert
            await using var ctx = await _fixture.CreateContextAsync();

            ///Act
            var result = await ctx.Database.SqlQueryRaw<bool>(
                """
                SELECT EXISTS (
                    SELECT 1 FROM information_schema.tables 
                    WHERE table_schema = 'public' 
                    AND table_name = 'bookings'
                ) AS "Value"
                """
                ).SingleAsync(ct);
            
            // Assert
            Assert.True(result);
        }
    }
}
