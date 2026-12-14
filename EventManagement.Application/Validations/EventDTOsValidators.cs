using EventManagement.Application.DTOs;
using FluentValidation;

namespace EventManagement.Application.Validations
{

    /// <summary>
    /// Базовый класс валидации
    /// </summary>
    public abstract class EventBaseValidation<T> : AbstractValidator<T> where T : IEventDTO
    {
        /// <summary>
        /// Конструктор
        /// </summary>
        public EventBaseValidation()
        {
            RuleFor(x => x.Title)
                .NotEmpty()
                .NotNull()
                .WithMessage("Название мероприятия не может быть пустым");
            RuleFor(x => x.StartAt)
                .NotEmpty()
               .WithMessage("Не указана дата начала мероприятия");
            RuleFor(x => x.EndAt)
               .NotEmpty()
               .WithMessage("Не указана дата окончания мероприятия");
            RuleFor(x => x.EndAt).GreaterThan(x => x.StartAt).WithMessage((x) => $"Дата окончания мероприятия {x.EndAt} должна быть больше даты начала мероприятия {x.StartAt}");
        }

    }
    /// <summary>
    /// Правила валидации
    /// </summary>
    public class CreateEventDTOValidation : EventBaseValidation<CreateEventDTO>
    {
        /// <summary>
        /// Конструктор
        /// </summary>
        public CreateEventDTOValidation()
        {
            RuleFor(x => x.TotalSeats).Must(x => x > 0).WithMessage("Количество мест для бронирования должно быть положительным");
        }

    }
    /// <summary>
    /// Правила валидации
    /// </summary>
    public class UpdateEventDTOValidation : EventBaseValidation<UpdateEventDTO>
    {
        /// <summary>
        /// Конструктор
        /// </summary>
        public UpdateEventDTOValidation()
        {
        }
    }

    /// <summary>
    /// Валидатор для EventFilterDTO
    /// </summary>
    public class EventFilterDTOValidation : AbstractValidator<EventFilterDTO>
    {
        /// <summary>
        /// Конструктор валидатора
        /// </summary>
        public EventFilterDTOValidation()
        {
            RuleFor(x => x.Title).NotEmpty().When(x => x.Title != null).WithMessage("Заголовок для фильтрации не должен быть пустым");
            RuleFor(x => x.Page).GreaterThan(0).WithMessage("Номер страницы должен быть неотрицательным");
            RuleFor(x => x.PageSize).GreaterThanOrEqualTo(1).WithMessage("Число элементов на странице должно быть >= 1");
            RuleFor(x => x.PageSize).LessThanOrEqualTo(1000).WithMessage("Число элементов на странице не должно превышать 1000");
            RuleFor(x => x).Custom((x, context) =>
            {
                if (x.From.HasValue && x.To.HasValue)
                {
                    if (x.To.Value < x.From.Value)
                    {
                        context.AddFailure(
                            propertyName: nameof(x.To),
                            errorMessage: $"Дата окончания фильтрации {x.To} должна быть больше или равна дате начала {x.From}"
                        );
                    }
                }
            });
        }
    }
}
