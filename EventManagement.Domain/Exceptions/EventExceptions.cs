using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EventManagement.Domain.Exceptions
{
    /// <summary>
    /// Исключение для отстутствующего мероприятия
    /// </summary>
    public class EventNotFoundedException : Exception
    {
        /// <summary>
        /// Идентификатор ненайденного мероприятия
        /// </summary>
        public Guid EventId { get; private set; }
        /// <summary>
        /// Конструктор
        /// </summary>
        /// <param name="Id">Идентификатор ненайденного мероприятия</param>
        public EventNotFoundedException(Guid Id) : base($"Мероприятие c Id={Id} не найдено")
        {
            EventId = Id;
        }
        /// <summary>
        /// Конструктор
        /// </summary>
        /// <param name="Id">Идентификатор ненайденного мероприятия</param>
        /// <param name="message">Сообщение</param>
        public EventNotFoundedException(Guid Id, string? message) : base(message)
        {
            EventId = Id;
        }
        /// <summary>
        ///  Конструктор
        /// </summary>
        /// <param name="Id">Идентификатор ненайденного мероприятия</param>
        /// <param name="message">Сообщение</param>
        /// <param name="innerException">Вложенное исключение</param>
        public EventNotFoundedException(Guid Id, string? message, Exception? innerException) : base(message, innerException)
        {
            EventId = Id;
        }

    }

    /// <summary>
    /// Исключение для отстутствующего мероприятия
    /// </summary>
    public class EventNoAvailableSeatsException : Exception
    {
        /// <summary>
        /// Идентификатор мероприятия с нехваткой мест
        /// </summary>
        public Guid EventId { get; private set; }
        /// <summary>
        /// Конструктор
        /// </summary>
        /// <param name="Id">Идентификатор мероприятия с нехваткой мест</param>
        public EventNoAvailableSeatsException(Guid Id) : base($"Нет доступных мест для мероприятия c Id={Id}")
        {
            EventId = Id;
        }
        /// <summary>
        /// Конструктор
        /// </summary>
        /// <param name="Id">Идентификатор мероприятия с нехваткой мест</param>
        /// <param name="message">Сообщение</param>
        public EventNoAvailableSeatsException(Guid Id, string? message) : base(message)
        {
            EventId = Id;
        }
        /// <summary>
        ///  Конструктор
        /// </summary>
        /// <param name="Id">Идентификатор мероприятия с нехваткой мест</param>
        /// <param name="message">Сообщение</param>
        /// <param name="innerException">Вложенное исключение</param>
        public EventNoAvailableSeatsException(Guid Id, string? message, Exception? innerException) : base(message, innerException)
        {
            EventId = Id;
        }
    }

}
