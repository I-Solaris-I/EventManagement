using EventManagement.Application.Abstractions.Persistence.Repositories;
using EventManagement.Application.Abstractions.Services;
using EventManagement.Application.DTOs;
using EventManagement.Application.Services;
using EventManagement.Application.Validations;
using EventManagement.Domain.Entities;
using EventManagement.Domain.Exceptions;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.Extensions.Logging;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EventManagement.Tests
{
    public class AuthServiceUnitTests
    {
        private CancellationToken ct => TestContext.Current.CancellationToken;
        private readonly Mock<IAsyncUserRepository> _repositoryMock;
        private readonly Mock<ILogger<AuthService>> _loggerMock;
        private readonly Mock<IValidator<RegisterDTO>> _validatorRMock;
        private readonly Mock<IPasswordHasher> _hasherMock;
        private readonly Mock<ITokenService> _tokenServiceMock;

        private readonly Mock<IUnitOfWork> _unitOfWorkMock;

        public AuthServiceUnitTests()
        {
            _repositoryMock = new();
            _loggerMock = new();
            _hasherMock = new();
            _tokenServiceMock = new();
            _unitOfWorkMock = new();
            _validatorRMock = new();
        }
        private AuthService Sut(IAsyncUserRepository? repository = null, IPasswordHasher? hasher = null, ITokenService? tokenService = null, IValidator<UpdateEventDTO>? validatorUE = null, IValidator<RegisterDTO>? validatorR = null, IUnitOfWork? uow = null, ILogger<AuthService>? logger = null)
        {
            return new AuthService(
                repository ?? _repositoryMock.Object,
                hasher ?? _hasherMock.Object,
                tokenService ?? _tokenServiceMock.Object,
                validatorR ?? _validatorRMock.Object,
                uow ?? _unitOfWorkMock.Object,
                logger ?? _loggerMock.Object);
        }

        private static User CreateUser(Guid? id = null, string login = "john",
       string passwordHash = "hash", UserRole role = UserRole.User)
       => new User(id ?? Guid.NewGuid(), login, passwordHash, role);


        [Fact]
        public async Task LoginAsync_ValidCredentials_ReturnsToken()
        {
            // Arrange
            var dto = new AuthDTO("john", "pwt");
            var user = CreateUser(login: dto.Login, passwordHash: "hash");
            const string expectedToken = "jwt-token";

            _repositoryMock.Setup(r => r.GetByLoginAsync(dto.Login, It.IsAny<CancellationToken>()))
                .ReturnsAsync(user);
            _hasherMock.Setup(h => h.VerifyPassword(dto.Password, user.PasswordHash))
                .Returns(true);
            _tokenServiceMock.Setup(t => t.GenerateToken(user.Id, user.Role))
                .Returns(expectedToken);

            // Act
            var result = await Sut().LoginAsync(dto, ct);

            // Assert
            Assert.Equal(expectedToken, result);
            _tokenServiceMock.Verify(t => t.GenerateToken(user.Id, user.Role), Times.Once);
        }

        [Fact]
        public async Task LoginAsync_UserNotFound_ThrowsUserInvalidCredentialsException()
        {
            // Arrange
            var dto = new AuthDTO("john", "pwd");
            _repositoryMock.Setup(r => r.GetByLoginAsync(dto.Login, It.IsAny<CancellationToken>()))
                .ReturnsAsync((User?)null);

            // Act && Assert
            await Assert.ThrowsAsync<UserInvalidCredentialsException>(() => Sut().LoginAsync(dto, ct));

            _tokenServiceMock.Verify(t => t.GenerateToken(It.IsAny<Guid>(), It.IsAny<UserRole>()), Times.Never);
        }

        [Fact]
        public async Task LoginAsync_WrongPassword_ThrowsUserInvalidCredentialsException()
        {
            // Arrange
            var dto = new AuthDTO("john", "wrong");
            var user = CreateUser(login: dto.Login);

            _repositoryMock.Setup(r => r.GetByLoginAsync(dto.Login, It.IsAny<CancellationToken>()))
                .ReturnsAsync(user);
            _hasherMock.Setup(h => h.VerifyPassword(dto.Password, user.PasswordHash))
                .Returns(false);

            // Act && Assert
            await Assert.ThrowsAsync<UserInvalidCredentialsException>(() => Sut().LoginAsync(dto, ct));
            _tokenServiceMock.Verify(t => t.GenerateToken(It.IsAny<Guid>(), It.IsAny<UserRole>()), Times.Never);
        }

        [Fact]
        public async Task RegisterAsync_ValidData_AddsUser()
        {
            // Arrange
            var dto = new RegisterDTO("john", "password", UserRole.User);
            const string hashed = "hash";
            _validatorRMock.Setup(v => v.Validate(dto))
.Returns(new FluentValidation.Results.ValidationResult { });

            _repositoryMock.Setup(r => r.IsExistsByLoginAsync(dto.Login, It.IsAny<CancellationToken>()))
                .ReturnsAsync(false);
            _hasherMock.Setup(h => h.HashPassword(dto.Password)).Returns(hashed);

            _repositoryMock.Setup(r => r.Add(It.IsAny<User>()));

            // Act
            await Sut().RegisterAsync(dto, ct);

            // Assert
            _repositoryMock.Verify(u => u.Add(It.IsAny<User>()), Times.Once());
            _unitOfWorkMock.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
            _hasherMock.Verify(h => h.HashPassword(dto.Password), Times.Once);
        }

        [Fact]
        public async Task RegisterAsync_InvalidData_ThrowsValidationException()
        {
            // Arrange
            var dto = new RegisterDTO("", "", UserRole.User);
         
            //Act
            await Assert.ThrowsAsync<ValidationException>(() => Sut(validatorR:new RegisterDTOValidation()).RegisterAsync(dto, ct));
            
            // Assert
            _repositoryMock.Verify(r => r.IsExistsByLoginAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
            _repositoryMock.Verify(r => r.Add(It.IsAny<User>()), Times.Never);
            _unitOfWorkMock.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
        }

        [Fact]
        public async Task RegisterAsync_LoginAlreadyExists_ThrowsUserNotUniqueException()
        {
            // Arrange
            var dto = new RegisterDTO("john", "password", UserRole.User);
            _repositoryMock.Setup(r => r.IsExistsByLoginAsync(dto.Login, It.IsAny<CancellationToken>()))
                .ReturnsAsync(true);
            _validatorRMock.Setup(v => v.Validate(dto))
            .Returns(new FluentValidation.Results.ValidationResult { });

            // Act && Assert
            await Assert.ThrowsAsync<UserNotUniqueException>(() => Sut().RegisterAsync(dto, ct));
            _repositoryMock.Verify(r => r.Add(It.IsAny<User>()), Times.Never);
            _unitOfWorkMock.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
        }

    }
}
