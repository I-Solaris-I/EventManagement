using EventManagement.Domain.Exceptions;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace EventManagement.WebApi.Filters
{
    /// <summary>
    /// Кастомный фильтр исключений
    /// </summary>
    public class BusinessExceptionFilter : ExceptionFilterAttribute
    {
        private readonly ILogger<BusinessExceptionFilter> _logger;
        private readonly ProblemDetailsFactory _problemDetailsFactory;

        /// <summary>
        /// Конструктор
        /// </summary>
        /// <param name="logger">Логгер</param>
        /// <param name="problemDetailsFactory">Фабрика для создания problemDetails</param>
        public BusinessExceptionFilter(ILogger<BusinessExceptionFilter> logger, ProblemDetailsFactory problemDetailsFactory)
        {
            _logger = logger;
            _problemDetailsFactory = problemDetailsFactory;
        }

        private void HandleProblemDetail(ExceptionContext context, int code, string? tile = null, string? details = null)
        {
            var problemDetails = _problemDetailsFactory.CreateProblemDetails(context.HttpContext, code, tile, detail: details);
            context.HttpContext.Response.ContentType = "application/problem+json";

            context.Result = new ObjectResult(problemDetails)
            {
                StatusCode = code,
            };
            context.ExceptionHandled = true;
        }
        private void HandleValidationProblemDetail(ExceptionContext context, int code, IEnumerable<ValidationFailure> Errors)
        {
            var msd = new ModelStateDictionary();
            if (Errors is not null)
            {
                foreach (var elem in Errors)
                {
                    msd.AddModelError(elem.PropertyName, elem.ErrorMessage);

                }
            }

            var validationProblemDetails = _problemDetailsFactory.CreateValidationProblemDetails(context.HttpContext, msd, code);
            context.HttpContext.Response.ContentType = "application/problem+json";
            context.Result = new ObjectResult(validationProblemDetails)
            {
                StatusCode = code,
            };
            context.ExceptionHandled = true;

        }
        /// <summary>
        /// Переопределённый метод
        /// </summary>
        /// <param name="context"></param>
        public override void OnException(ExceptionContext context)
        {
            var httpContext = context.HttpContext;


            switch (context.Exception)
            {
                case EventBusinessException ebe:
                    _logger.LogWarning(ebe, "Event Business Exception, Code={Code}, Method={Method}, Path={Path}", ebe.Code, httpContext.Request.Method, httpContext.Request.Path);

                    var statusCodeByEventErrorCode = ebe.Code switch
                    {
                        EventBusinessErrorCode.NotFound => StatusCodes.Status404NotFound,
                        EventBusinessErrorCode.AlreadyStarted => StatusCodes.Status400BadRequest,
                        EventBusinessErrorCode.HasNoAvailableSeats => StatusCodes.Status409Conflict,
                        _ => StatusCodes.Status400BadRequest
                    };
                    HandleProblemDetail(context, statusCodeByEventErrorCode, "Event Business Exception", ebe.Message);

                    break;

                case UserBusinessException ube:
                    _logger.LogWarning(ube, "User Business Exception, Code={Code}, Method={Method}, Path={Path}", ube.Code, httpContext.Request.Method, httpContext.Request.Path);

                    var statusCodeByUserErrorCode = ube.Code switch
                    {
                        UserBuisnessErorCode.NotFound => StatusCodes.Status404NotFound,
                        UserBuisnessErorCode.NotUnique => StatusCodes.Status409Conflict,
                        UserBuisnessErorCode.InvalidCredentials => StatusCodes.Status400BadRequest,
                        UserBuisnessErorCode.BookingLimit => StatusCodes.Status409Conflict,

                        _ => StatusCodes.Status400BadRequest
                    };
                    HandleProblemDetail(context, statusCodeByUserErrorCode, "User Business Exception", ube.Message);

                    break;

                case BookingBusinessException bbe:
                    _logger.LogWarning(bbe, "Booking Business Exception, Code={Code}, Method={Method}, Path={Path}", bbe.Code, httpContext.Request.Method, httpContext.Request.Path);

                    var statusCodeByBookingErrorCode = bbe.Code switch
                    {
                        BookingBusinessErrorCode.NotFound => StatusCodes.Status404NotFound,
                        BookingBusinessErrorCode.PermissionDenied => StatusCodes.Status403Forbidden,
          
                         _ => StatusCodes.Status400BadRequest
                    };
                    HandleProblemDetail(context, statusCodeByBookingErrorCode, "Booking Business Exception", bbe.Message);

                    break;
                case ArgumentNullException ane:                  
                        _logger.LogWarning(ane, "Argument null exception, ParamName={ParamName}, Method={Method}, Path={Path}",
                            ane.ParamName,
                            httpContext.Request.Method,
                            httpContext.Request.Path);
                        HandleProblemDetail(context, StatusCodes.Status400BadRequest, "Argument is null", ane.Message);
                        break;
                case ArgumentException ae:
                    _logger.LogWarning(ae, "Argument Exception, ParamName={ParamName}, Method={Method}, Path={Path}", ae.ParamName,
                            httpContext.Request.Method,
                            httpContext.Request.Path);
                    HandleProblemDetail(context, StatusCodes.Status400BadRequest, "Argument Exception", ae.Message);
                    break;



                case ValidationException ve:
                    _logger.LogWarning(ve, "Validation exception, Method={Method}, Path={Path}",
                         httpContext.Request.Method,
                         httpContext.Request.Path);
                    HandleValidationProblemDetail(context, StatusCodes.Status400BadRequest, ve.Errors);
                    break;




            }
        }
    }
}
