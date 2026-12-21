

namespace EventManagement.Domain.Exceptions
{
    /// <summary>
    /// Коды бизнес-ошибок, связанных с пользователем
    /// </summary>
    public enum UserBuisnessErorCode
    {
        /// <summary>
        /// Пользователь не найден
        /// </summary>
        NotFound,
        /// <summary>
        /// Неверные переданные учётные данные
        /// </summary>
        InvalidCredentials,
        /// <summary>
        /// Пользователь не уникален
        /// </summary>
        NotUnique,
        /// <summary>
        /// Лимит бронирований
        /// </summary>
        BookingLimit,
    }

    /// <summary>
    /// Бизнес-исключение для пользователя
    /// </summary>
    public abstract class UserBusinessException : Exception
    {
        /// <summary>
        /// Идентификатор пользователя
        /// </summary>
        public UserBuisnessErorCode Code { get; }
        /// <summary>
        /// Конструктор
        /// </summary>
        /// <param name="code">Код ошибки</param>
        /// <param name="message">Сообщение</param>
        /// <param name="inner">Вложенное исключение</param>
        protected UserBusinessException(UserBuisnessErorCode code, string message, Exception? inner = null)
            : base(message, inner)
        {
            Code = code;
        }
    }

    /// <summary>
    /// Пользователь 
    /// </summary>
    public class UserNotFoundException : UserBusinessException
    {
        /// <summary>
        /// Идентификатор ненайденного пользователя
        /// </summary>
        public Guid UserId { get; }
        /// <summary>
        /// Конструктор
        /// </summary>
        /// <param name="userId">Идентификатор пользователя</param>
        public UserNotFoundException(Guid userId)
            : base(UserBuisnessErorCode.NotFound, $"Пользователь {userId} не найден")
        {
            UserId = userId;
        }

    }

    /// <summary>
    /// Ошибка аутентификации (неверный логин или пароль)
    /// </summary>
    public class UserInvalidCredentialsException : UserBusinessException
    {

        /// <summary>
        /// Конструктор
        /// </summary>
        public UserInvalidCredentialsException()
            : base(UserBuisnessErorCode.InvalidCredentials, $"Неверный логин или пароль")
        {
        }
    }
    /// <summary>
    /// Ошибка аутентификации (неверный логин или пароль)
    /// </summary>
    public class UserNotUniqueException : UserBusinessException
    {

        /// <summary>
        /// Конструктор
        /// </summary>
        public UserNotUniqueException()
            : base(UserBuisnessErorCode.NotUnique, $"Пользователь не уникален")
        {
        }
    }

    /// <summary>
    /// Превышение колиества бронирований на юзера
    /// </summary>
    public class UserBookingLimitException : UserBusinessException
    {
        /// <summary>
        /// Лимит
        /// </summary>
        public int Limit { get; private set; }
        /// <summary>
        /// Идентификатор пользователя
        /// </summary>
        public Guid UserId { get; private set; }
        /// <summary>
        /// Конструктор
        /// </summary>
        /// <param name="userId">Идентификатор пользователя</param>
        /// <param name="limit">Предел бронирований</param>
        public UserBookingLimitException(Guid userId, int limit)
            : base(UserBuisnessErorCode.BookingLimit, $"Для пользователя {userId} невозможно создать бронирование, так как будет превышен лимит {limit} шт.")
        {
            Limit = limit;
            UserId = userId;
        }
    }
}
