using EventManagement.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EventManagement.Domain.Exceptions
{

    /// <summary>
    /// Код бизнес-ошибки бронирования
    /// </summary>
    public enum BookingBusinessErrorCode
    {
        /// <summary>
        /// Бронь не найдена
        /// </summary>
        NotFound,
        /// <summary>
        /// Действие с бронью запрещено
        /// </summary>
        PermissionDenied,
 
        /// <summary>
        /// Лимит бронирований по пользователю
        /// </summary>
        UserBookingLimit,
        /// <summary>
        /// Неверный статус брони
        /// </summary>
        BookingInvalidStatus,

    }
    /// <summary>
    /// Бизнес-исключение для брони
    /// </summary>
    public abstract class BookingBusinessException : Exception
    {
        /// <summary>
        /// Идентификатор бронирования
        /// </summary>
        public BookingBusinessErrorCode Code { get; }
        /// <summary>
        /// Конструктор
        /// </summary>
        /// <param name="code">Код ошибки</param>
        /// <param name="message">Сообщение</param>
        /// <param name="inner">Вложенное исключение</param>
        protected BookingBusinessException(BookingBusinessErrorCode code, string message, Exception? inner = null)
            : base(message, inner)
        {
            Code = code;
        }
    }
    /// <summary>
    /// Бронирование не найдено
    /// </summary>
    public class BookingNotFoundException : BookingBusinessException
    {
        /// <summary>
        /// Конструктор
        /// </summary>
        /// <param name="bookingId">Идентификатор бронирования</param>
        public BookingNotFoundException(Guid bookingId)
            : base(BookingBusinessErrorCode.NotFound, $"Бронь {bookingId} не найдена") { }
    }

    /// <summary>
    /// Доступ к операции с бронированием запрещён
    /// </summary>
    public class BookingPermissionDeniedException : BookingBusinessException
    {
        /// <summary>
        /// Идентификатор бронирования
        /// </summary>
        public Guid BookingId { get; }
        /// <summary>
        /// Конструктор
        /// </summary>
        /// <param name="bookingId"></param>
        public BookingPermissionDeniedException(Guid bookingId)
      : base(BookingBusinessErrorCode.PermissionDenied, $"Действие с бронью {bookingId} недоступно")
        {
            BookingId = bookingId;
        }
    }


 

    
    /// <summary>
    /// Бронирование в неверном статусе
    /// </summary>
    public class BookingInvalidStatusException : BookingBusinessException
    {
        /// <summary>
        /// Идентификатор бронирования
        /// </summary>
        public Guid BookingId { get; }
        /// <summary>
        /// Текущий статус
        /// </summary>
        public BookingStatus CurrentStatus { get; }
        /// <summary>
        /// Ожидаемые статусы
        /// </summary>
        public BookingStatus[] ExpectedStatuses { get; }
        /// <summary>
        /// Конструктор
        /// </summary>
        /// <param name="bookingId">Идентификатор брони</param>
        /// <param name="current">Текущий статус</param>
        /// <param name="expected">Ожидаемые статусы</param>
        public BookingInvalidStatusException(Guid bookingId, BookingStatus current, BookingStatus[] expected)
            : base(BookingBusinessErrorCode.BookingInvalidStatus, $"Бронь {bookingId} имеет статус {current}, ожидаются {string.Join(",", expected)}")
        {
            BookingId = bookingId;
            CurrentStatus = current;
            ExpectedStatuses = expected;
        }
    }
}
