using EventManagement.Application.Abstractions.Services;
using EventManagement.Application.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace EventManagement.WebApi.Controllers
{
    /// <summary>
    /// Контроллер бронирования мероприятий
    /// </summary>
    [Route("[controller]")]
    [Authorize]
    [ApiController]
    public class BookingsController : ControllerBase
    {
        private readonly ILogger<BookingsController> _logger;
        private readonly IBookingService _bookingService;
        /// <summary>
        /// Конструктор
        /// </summary>
        /// <param name="bookingService">Сервис бронирования мероприятий</param>
        /// <param name="logger">Логгер</param>
        public BookingsController(IBookingService bookingService, ILogger<BookingsController> logger)
        {
            _bookingService = bookingService;
            _logger = logger;
        }
        /// <summary>
        /// Получить информацию о бронировании
        /// </summary>
        /// <param name="id">Идентификатор брони</param>
        /// <param name="ct">Токен отмены </param>
        /// <returns></returns>
        /// <response code="200">Получена информация о бронировании</response>
        /// <response code="401">Пользователь не аутентифицирован</response>
        /// <response code="404">Бронь не найдена</response>

        [HttpGet("{id}")]
        public async Task<ActionResult<BookingDTO>> GetBooking([FromRoute] Guid id, CancellationToken ct)
        {
            var userId = Guid.Parse(User.Claims.First(a => a.Type == ClaimTypes.NameIdentifier).Value);

            return Ok(await _bookingService.GetBookingByIdAsync(id, userId, ct));
        }

        /// <summary>
        /// Отменить бронирование
        /// </summary>
        /// <param name="id">Идентификатор бронирования</param>
        /// <param name="ct">Токен отмены</param>
        /// <returns></returns>
        /// <response code="204">Бронь успешно отменена</response>
        /// <response code="401">Пользователь не аутентифицирован</response>
        /// <response code="403">Недостаточно прав для отмены бронирования</response>
        /// <response code="404">Бронь не найдена</response>

        [HttpDelete("{id}")]
        public async Task<ActionResult> CancelBooking([FromRoute] Guid id, CancellationToken ct)
        {
            var userId = Guid.Parse(User.Claims.First(a => a.Type == ClaimTypes.NameIdentifier).Value);
            var isAdmin = User.IsInRole("Admin");

            await _bookingService.CancelBookingAsync(id, userId, isAdmin, ct);
            return NoContent();
        }
    }
}
