using EventManagement.Application.Abstractions.Services;
using EventManagement.Application.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace EventManagement.WebApi.Controllers
{

    /// <summary>
    /// Контроллер аутентификации
    /// </summary>
    [Route("[controller]")]
    [ApiController]
    public class AuthController(IAuthService authService) : ControllerBase
    {
        private readonly IAuthService _authService = authService;
        /// <summary>
        /// Регистрация
        /// </summary>
        /// <param name="data">Данные регистрации</param>
        /// <param name="ct">Токен отмены</param>
        /// <returns></returns>
        /// <response code="204">Пользователь успешно зарегистрирован</response>
        /// <response code="409">Пользователь не уникален</response>
        [HttpPost("registration")]
        public async Task<ActionResult> Registration([FromBody] RegisterDTO data, CancellationToken ct = default)
        {
            await _authService.RegisterAsync(data, ct);
            return NoContent();
        }

        /// <summary>
        /// Аутентификация
        /// </summary>
        /// <param name="data">Данные аутентификации</param>
        /// <param name="ct">Токен отмены</param>
        /// <returns></returns>
        /// <response code="202">Аутентификация успешна, выдан JWT-токен</response>
        /// <response code="400">Неверный логин или пароль</response>
        [HttpPost("login")]

        public async Task<ActionResult<string>> Login([FromBody] AuthDTO data, CancellationToken ct = default)
        {
            return Ok(await _authService.LoginAsync(data, ct));
        }
    }
}
