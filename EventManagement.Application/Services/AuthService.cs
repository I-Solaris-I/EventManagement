using EventManagement.Application.Abstractions.Persistence.Repositories;
using EventManagement.Application.Abstractions.Services;
using EventManagement.Application.DTOs;
using FluentValidation;
using EventManagement.Domain.Entities;
using Microsoft.Extensions.Logging;
using EventManagement.Domain.Exceptions;

namespace EventManagement.Application.Services
{

    /// <summary>
    ///  Сервис аутентификации
    /// </summary>
    public class AuthService : IAuthService
    {
        private readonly IAsyncUserRepository _repository;
        private readonly ILogger<AuthService> _logger;
        private readonly IPasswordHasher _hasher;
        private readonly ITokenService _tokenService;
        private readonly IUnitOfWork _uow;
        private readonly IValidator<RegisterDTO> _validator;

        /// <summary>
        /// Конструктор
        /// </summary>
        /// <param name="repository">Репозиторий пользователей</param>
        /// <param name="logger">Логгер</param>
        /// <param name="hasher">Хешер паролей</param>
        /// <param name="tokenService">Сервис токенов</param>
        /// <param name="validator">Валидатор</param>
        /// <param name="uow">Единица работы</param>

        public AuthService(IAsyncUserRepository repository, IPasswordHasher hasher, ITokenService tokenService, IValidator<RegisterDTO> validator, IUnitOfWork uow, ILogger<AuthService> logger)
        {
            _repository = repository;
            _logger = logger;
            _hasher = hasher;
            _tokenService = tokenService;
            _validator = validator;
            _uow = uow;
        }

        ///<inheritdoc/>
        public async Task<string> LoginAsync(AuthDTO data, CancellationToken ct = default)
        {
            var user = await _repository.GetByLoginAsync(data.Login, ct) ?? throw new UserInvalidCredentialsException();
            if (!_hasher.VerifyPassword(data.Password, user.PasswordHash)) throw new UserInvalidCredentialsException();
            var token = _tokenService.GenerateToken(user.Id, user.Role);
            _logger.LogInformation("Для пользователя - {userId}, c логином - {userLogin}", user.Id, user.Login);
            return token;
        }
        ///<inheritdoc/>
        public async Task RegisterAsync(RegisterDTO data, CancellationToken ct = default)
        {
            var valid = _validator.Validate(data);
            if (!valid.IsValid) throw new ValidationException(valid.Errors);
            if (await _repository.IsExistsByLoginAsync(data.Login, ct)) throw new UserNotUniqueException();
            _repository.Add(new User(data.Login, _hasher.HashPassword(data.Password), data.Role));
            await _uow.SaveChangesAsync(ct);
            _logger.LogInformation("Пользователь зарегистрирован");
        }
    }
}
