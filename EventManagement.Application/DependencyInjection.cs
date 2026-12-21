using EventManagement.Application.Abstractions.Services;
using EventManagement.Application.DTOs;
using EventManagement.Application.Services;
using EventManagement.Application.Validations;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace EventManagement.Application;

/// <summary>
/// Класс-расширение для DependencyInjection в Application
/// </summary>
public static class DependencyInjection
{
    /// <summary>
    /// Метод внедрения application - сервисов
    /// </summary>
    /// <param name="services"><see cref="IServiceCollection"/></param>
    /// <returns></returns>
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IValidator<CreateEventDTO>, CreateEventDTOValidation>();
        services.AddScoped<IValidator<UpdateEventDTO>, UpdateEventDTOValidation>();
        services.AddScoped<IValidator<EventFilterDTO>, EventFilterDTOValidation>();
        services.AddScoped<IValidator<RegisterDTO>, RegisterDTOValidation>();

        services.AddScoped<IAuthService, AuthService>();

        services.AddScoped<IEventService, EventService>();
        services.AddScoped<IBookingService, BookingService>();

        return services;
    }
}
