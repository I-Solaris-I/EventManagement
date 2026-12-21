using EventManagement.Application.DTOs;
using FluentValidation;

namespace EventManagement.Application.Validations
{
    /// <summary>
    /// Валидатор модели регистрации
    /// </summary>
    public class RegisterDTOValidation : AbstractValidator<RegisterDTO>

    {
        /// <summary>
        /// Конструктор
        /// </summary>
        public RegisterDTOValidation()
        {
            RuleFor(x => x.Login).NotEmpty().WithMessage("Логин не может быть пустым");
            RuleFor(x => x.Password).NotEmpty().WithMessage("Пароль не может быть пустым");

        }
    }
}
