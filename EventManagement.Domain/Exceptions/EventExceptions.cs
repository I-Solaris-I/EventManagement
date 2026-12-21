using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EventManagement.Domain.Exceptions
{
    /// <summary>
    /// Код бизнес-ошибки мероприятия
    /// </summary>
    public enum EventBusinessErrorCode
    {
        /// <summary>
        /// Мероприятия не найдено
        /// </summary>
        NotFound,
        /// <summary>
        /// Мероприятие уже началось
        /// </summary>
        AlreadyStarted,
        /// <summary>
        /// Нет доступных мест на мероприятии
        /// </summary>
        HasNoAvailableSeats,

    }

    /// <summary>
    /// Бизнес-исключение для ме
    /// </summary>
    public abstract class EventBusinessException : Exception
    {
        /// <summary>
        /// Код ошибки
        /// </summary>
        public EventBusinessErrorCode Code { get; }
        /// <summary>
        /// Конструктор
        /// </summary>
        /// <param name="code">Код ошибки</param>
        /// <param name="message">Сообщение</param>
        /// <param name="inner">Вложенное исключение</param>
        protected EventBusinessException(EventBusinessErrorCode code, string message, Exception? inner = null)
            : base(message, inner)
        {
            Code = code;
        }
    }


    /// <summary>
    /// Событие не найдено
    /// </summary>
    public class EventNotFoundException : EventBusinessException
    {
        /// <summary>
        /// Идентификатор мероприятия
        /// </summary>
        public Guid EventId { get; }
        /// <summary>
        /// Конструктор
        /// </summary>
        /// <param name="eventId">Идентификатор мероприятия</param>
        public EventNotFoundException(Guid eventId)
            : base(EventBusinessErrorCode.NotFound, $"Нет доступных мест для мероприятия {eventId}")
        {
            EventId = eventId;
        }
    }

    /// <summary>
    /// Событие бронирования
    /// </summary>
    public class EventNoAvailableSeatsException : EventBusinessException
    {
        /// <summary>
        /// Идентификатор начавшегося события
        /// </summary>
        public Guid EventId { get; private set; }
        /// <summary>
        /// Конструктор
        /// </summary>
        /// <param name="eventId">Идентификатор начавшегося события</param>
        public EventNoAvailableSeatsException(Guid eventId)
            : base(EventBusinessErrorCode.HasNoAvailableSeats, $"Событие {eventId} уже началось")
        {
            EventId = eventId;
        }
    }

    /// <summary>
    /// Событие уже началось
    /// </summary>
    public class EventAlreadyStartedException : EventBusinessException
    {
        /// <summary>
        /// Идентификатор начавшегося события
        /// </summary>
        public Guid EventId { get; private set; }
        /// <summary>
        /// Конструктор
        /// </summary>
        /// <param name="eventId">Идентификатор начавшегося события</param>
        public EventAlreadyStartedException(Guid eventId)
            : base(EventBusinessErrorCode.AlreadyStarted, $"Бронирование невозможно. Событие {eventId} уже началось")
        {
            EventId = eventId;
        }
    }



    /*
    /// <summary>
    /// Исключение для отстутствующего мероприятия
    /// </summary>
    public class EventNotFoundedException1 : Exception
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
    */
    /*/// <summary>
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
    }*/

}
