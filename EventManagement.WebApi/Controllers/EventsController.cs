using EventManagement.Application.Abstractions.Services;
using EventManagement.Application.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using System.Security.Claims;

namespace EventManagement.WebApi.Controllers
{
    /// <summary>
    /// Контроллер мероприятий
    /// </summary>
    [ApiController]
    [Route("[controller]")]
    [Authorize]
    public class EventsController : ControllerBase
    {
        private readonly ILogger<EventsController> _logger;
        private readonly IEventService _eventService;
        private readonly IBookingService _bookingService;
        /// <summary>
        /// Конструктор
        /// </summary>
        /// <param name="eventService">Репозиторий мероприятий</param>
        /// <param name="bookingService">Репозиторий бронкй</param>
        /// <param name="logger">логгер</param>
        public EventsController(IEventService eventService, IBookingService bookingService, ILogger<EventsController> logger)
        {
            _eventService = eventService;
            _bookingService = bookingService;
            _logger = logger;
        }
        /// <summary>
        /// Получить мероприятия с возможностью фильтрации и пагинации
        /// </summary>
        /// <param name="title">Наименование для фильтрации</param>
        /// <param name="from">Дата с для фильтрации</param>
        /// <param name="to">Дата по для фильтрации</param>
        /// <param name="page">Номер страницы для выдачи данных</param>
        /// <param name="pageSize">Кол-во элементов на странице</param>
        /// <param name="ct">Токен отмены</param>
        /// <returns></returns>
        /// <response code="200">Возвращается список мероприятий</response>
        /// <response code="401">Пользователь не аутентифицирован</response>

        [HttpGet]
        public async Task<ActionResult<PaginatedResultDto<EventDTO>>> GetEvents([FromQuery] string? title, [FromQuery] DateTime? from, [FromQuery] DateTime? to, [FromQuery] int page = 1, [FromQuery] int pageSize = 10, CancellationToken ct = default)
        {
            return await _eventService.GetFilteredEventsAsync(new EventFilterDTO(title, from, to, page, pageSize), ct);
        }
        /// <summary>
        /// Получить мероприятие по идентификатору
        /// </summary>
        /// <param name="id">Идентификатор мероприятия</param>
        /// <param name="ct">Токен отмены</param>
        /// <returns></returns>
        /// <response code="200">Мероприятие получено</response>
        /// <response code="401">Пользователь не аутентифицирован</response>

        [HttpGet("{id}")]
        public async Task<ActionResult<EventDTO>> GetEventById([FromRoute][Required] Guid id, CancellationToken ct)
        {
            return Ok(await _eventService.GetEventByIdAsync(id, ct));

        }
        /// <summary>
        /// Создать бронь мероприятия
        /// </summary>
        /// <param name="id">Идентификатор мероприятия</param>
        /// <param name="ct">Токен отмены</param>
        /// <returns></returns>
        /// <response code="202">Бронь создана, ожидает обработки</response>
        /// <response code="400">Мероприятие уже началось, бронирование невозможно</response>
        /// <response code="401">Пользователь не аутентифицирован</response>
        /// <response code="404">Мероприятие не найдено, бронирование невозможно</response>
        /// <response code="409">У мероприятия недостаточно свободных мест для бронирования/Превышен лимит мет на бронирования для пользователя</response>

        [HttpPost("{id}/book")]
        public async Task<ActionResult<BookingDTO>> CreateBooking([FromRoute] Guid id, CancellationToken ct)
        {
            var userId = Guid.Parse(User.Claims.First(a => a.Type == ClaimTypes.NameIdentifier).Value);
            var booking = await _bookingService.CreateBookingAsync(id, userId, ct);
            return AcceptedAtAction(nameof(BookingsController.GetBooking), nameof(BookingsController).Replace("controller", "", StringComparison.InvariantCultureIgnoreCase), new { id = booking.Id }, booking);
        }


        /// <summary>
        /// Обновить мероприятие
        /// </summary>
        /// <param name="model">Модель данных мероприятия для изменения</param>
        /// <param name="id">Идентификатор мероприятия</param>
        /// <param name="ct">Токен отмены</param>
        /// <returns></returns>
        /// <response code="204">Мероприятие обновлено</response>
        /// <response code="401">Пользователь не аутентифицирован</response>
        /// <response code="403">Пользователь не имеет необходимых прав</response>
        /// <response code="404">Мероприятие не найдено</response>
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult> UpdateEvent([FromBody][Required] UpdateEventDTO model, [FromRoute][Required] Guid id, CancellationToken ct)
        {
            await _eventService.UpdateEventAsync(id, model, ct);
            return NoContent();
        }
        /// <summary>
        /// Создать мероприятие 
        /// </summary>
        /// <param name="model">Модель данных мероприятия для создания</param>
        /// <param name="ct">Токен отмены</param>
        /// <returns></returns>
        /// <response code="201">Мероприятие создано</response>
        /// <response code="400">Ошибка валидации переданных данных для создания мероприятия</response>
        /// <response code="401">Пользователь не аутентифицирован</response>
        /// <response code="403">Пользователь не имеет необходимых прав</response>
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<Guid>> AddEvent([FromBody][Required] CreateEventDTO model, CancellationToken ct)
        {
            var eventId = await _eventService.CreateEventAsync(model, ct);
            return CreatedAtAction(nameof(GetEventById), new { id = eventId }, eventId);
        }
        /// <summary>
        /// Удалить мероприятие 
        /// </summary>
        /// <param name="id">Идентификатор мероприятия</param>
        /// <param name="ct">Токен отмены</param>
        /// <returns></returns>
        /// <response code="204">Мероприятие удалено</response>
        /// <response code="401">Пользователь не аутентифицирован</response>
        /// <response code="403">Пользователь не имеет необходимых прав</response>
        /// <response code="404">Мероприятие не найдено</response>
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult> RemoveEvent([FromRoute][Required] Guid id, CancellationToken ct)
        {
            await _eventService.RemoveEventAsync(id, ct);
            return NoContent();
        }

    }
}
