using EventManagement.Application.Abstractions.Persistence.Repositories;
using EventManagement.Application.Abstractions.Services;
using EventManagement.Application.DTOs;
using EventManagement.Domain.Entities;
using EventManagement.Domain.Exceptions;
using FluentValidation;
using Microsoft.Extensions.Logging;


namespace EventManagement.Application.Services
{
    /// <summary>
    /// Сервиc для работы с мероприятиями
    /// </summary>
    public class EventService : IEventService
    {
        private readonly IAsyncEventRepository _repository;
        private readonly IUnitOfWork _uow;

        private readonly IValidator<EventFilterDTO> _validatorEF;
        private readonly IValidator<CreateEventDTO> _validatorCE;
        private readonly IValidator<UpdateEventDTO> _validatorUE;

        private readonly ILogger<EventService> _logger;

        /// <summary>
        /// Конструктор сервиса
        /// </summary>
        /// <param name="repository">Репозиторий мероприятий</param>
        /// <param name="logger">Логгер</param>
        /// <param name="validatorCE">Валидатор DTO создания мероприятия</param>
        /// <param name="validatorUE">Валидатор DTO обновления мероприятия</param>
        /// <param name="validatorEF">Валидатор фильтра выдачи мероприятий</param>
        /// <param name="uow">Единица работы</param>
        public EventService(IAsyncEventRepository repository,
            ILogger<EventService> logger,
            IValidator<CreateEventDTO> validatorCE,
            IValidator<UpdateEventDTO> validatorUE,
            IValidator<EventFilterDTO> validatorEF,
            IUnitOfWork uow)
        {
            _repository = repository;
            _validatorCE = validatorCE;
            _validatorUE = validatorUE;

            _validatorEF = validatorEF;
            _logger = logger;
            _uow = uow;
        }
        /// <inheritdoc path="summary|param|returns"/>
        /// <exception cref="ValidationException"></exception>
        public async Task<Guid> CreateEventAsync(CreateEventDTO model, CancellationToken ct = default)
        {
            if (model == null) throw new ArgumentNullException(nameof(model));
            _logger.LogInformation($"Вызван метод {nameof(CreateEventAsync)}");
            var result = _validatorCE.Validate(model);
            if (!result.IsValid) throw new ValidationException(result.Errors);
            var newEvent = new Event(model.Title, model.StartAt, model.EndAt, model.TotalSeats, model.Description);
            _repository.Add(newEvent);
            await _uow.SaveChangesAsync(ct);
            _logger.LogInformation($"Мероприятия c {newEvent.Id} создано");
            return newEvent.Id;
        }
        /// <inheritdoc path="summary|param|returns"/>
        /// <exception cref="EventNotFoundedException"></exception>
        /// <exception cref="ValidationException"></exception>
        public async Task UpdateEventAsync(Guid id, UpdateEventDTO model, CancellationToken ct = default)
        {
            _logger.LogInformation($"Вызван метод {nameof(UpdateEventAsync)}");

            if (model == null) throw new ArgumentNullException(nameof(model));

            var result = _validatorUE.Validate(model);
            if (!result.IsValid) throw new ValidationException(result.Errors);

            var evt = await _repository.GetByIdAsync(id, ct);
            if (evt == null) throw new EventNotFoundedException(id);

            evt.UpdateEvent(model.Title, model.StartAt, model.EndAt, model.Description);
            _repository.Update(evt);
            await _uow.SaveChangesAsync(ct);
            _logger.LogInformation($"Мероприятия c {id} обновлено");
        }
        /// <inheritdoc path="summary|param|returns"/>
        public async Task<List<EventDTO>> GetAllEventsAsync(CancellationToken ct = default)
        {
            _logger.LogInformation($"Вызван метод {nameof(GetAllEventsAsync)}");
            var events = (await _repository.GetAllAsync(ct)).Select(EventDTO.GetModel).ToList();
            _logger.LogInformation($"Мероприятия выгружены");
            return events;
        }


        /// <inheritdoc path="summary|param|returns"/>
        /// <exception cref="ArgumentNullException"></exception>
        /// <exception cref="ValidationException"></exception>
        public async Task<PaginatedResultDto<EventDTO>> GetFilteredEventsAsync(EventFilterDTO model, CancellationToken ct = default)
        {
            if (model == null) throw new ArgumentNullException(nameof(model));
            var result = _validatorEF.Validate(model);
            if (!result.IsValid) throw new ValidationException(result.Errors);


            var result1 = await _repository.GetAllPaginatedAsync(model, ct);
            _logger.LogInformation($"Мероприятия выгружены");
            return new PaginatedResultDto<EventDTO>()
            {
                Items = result1.Items.Select(EventDTO.GetModel).ToList(),
                PageSize = result1.PageSize,
                Page = result1.Page,
                Total = result1.Total,
            };
        }


        /// <inheritdoc path="summary|param|returns"/>
        /// <exception cref="EventNotFoundedException"></exception>
        public async Task<EventDTO> GetEventByIdAsync(Guid id, CancellationToken ct = default)
        {
            _logger.LogInformation($"Вызван метод {nameof(GetEventByIdAsync)}");

            var evt = await _repository.GetByIdAsync(id, ct);
            if (evt == null) throw new EventNotFoundedException(id);
            _logger.LogInformation($"Мероприятие с {evt.Id} получено");
            return EventDTO.GetModel(evt);
        }

        /// <inheritdoc path="summary|param|returns"/>
        /// <exception cref="EventNotFoundedException"></exception>
        public async Task RemoveEventAsync(Guid id, CancellationToken ct = default)
        {
            _logger.LogInformation($"Вызван метод {nameof(RemoveEventAsync)}");
            if (!await _repository.IsExistAsync(id, ct)) throw new EventNotFoundedException(id);
            _repository.Remove(id);
            await _uow.SaveChangesAsync(ct);
            _logger.LogInformation($"Мероприятие с {id} удалено");

        }


    }
}
