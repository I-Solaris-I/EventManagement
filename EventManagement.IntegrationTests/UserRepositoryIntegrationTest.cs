using EventManagement.Application.Abstractions.Persistence.Repositories;
using EventManagement.Domain.Entities;
using EventManagement.Infrastructure.Persistence;
using EventManagement.Infrastructure.Persistence.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EventManagement.IntegrationTests
{
    [Collection("Database")]
    public class UserRepositoryIntegrationTest
    {
        private readonly DatabaseFixture _fixture;

        public UserRepositoryIntegrationTest(DatabaseFixture fixture)
        {
            _fixture = fixture;
        }


        private CancellationToken ct => TestContext.Current.CancellationToken;
        private IAsyncUserRepository Sut(AppDbContext context)
        {
            return new UserRepository(context);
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
        public async Task IsExistsByLoginAsync_WhenUserExists_ReturnTrue()
        {
            // Arrange
            await _fixture.ResetDatabaseAsync();
            var id = Guid.NewGuid();
            await using var arrangeContext = await _fixture.CreateContextAsync();
            var user = NewTestUser(id);
            arrangeContext.Add(user);
            await arrangeContext.SaveChangesAsync(ct);
            // Act
            await using var actContext = await _fixture.CreateContextAsync();
            var result = await Sut(actContext).IsExistsByLoginAsync(user.Login, ct);

            // Assert
            Assert.True(result);
        }
        [Fact]
        public async Task IsExistByLoginAsync_WhenUserNotExists_ReturnFalse()
        {
            // Arrange
            await _fixture.ResetDatabaseAsync();
            var login = "someLogin";
            // Act
            await using var actContext = await _fixture.CreateContextAsync();
            var result = await Sut(actContext).IsExistsByLoginAsync(login, ct);

            // Assert
            Assert.False(result);
        }

        [Fact]
        public async Task GetByLoginAsync_WhenUserNotExists_ShouldReturnNull()
        {
            //Arrange
            await _fixture.ResetDatabaseAsync();
            var login = "someLogin";

            //Act
            await using var actContext = await _fixture.CreateContextAsync();
            var result = await Sut(actContext).GetByLoginAsync(login, ct);

            //Assert
            Assert.Null(result);

        }

        [Fact]
        public async Task GetByLoginAsync_WhenUserExists_ShouldReturnUser()
        {
            //Arrange
            await _fixture.ResetDatabaseAsync();
            var id = Guid.NewGuid();
            await using var arrangeContext = await _fixture.CreateContextAsync();
            var user = NewTestUser(id);
            arrangeContext.Add(user);
            await arrangeContext.SaveChangesAsync(ct);
            //Act
            await using var actContext = await _fixture.CreateContextAsync();
            var result = await Sut(actContext).GetByLoginAsync(user.Login, ct);

            //Assert
            Assert.NotNull(result);
            Assert.IsType<User>(result, exactMatch: false);
            Assert.Equal(user.Login, result.Login);


        }


    }
}
