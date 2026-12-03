
using EventManagement.Application.Abstractions.Persistence.Repositories;
using EventManagement.Infrastructure.Persistence;
using EventManagement.Infrastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace EventManagement.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<AppDbContext>(options => options.UseNpgsql(configuration.GetConnectionString("DefaultConnection")));
        services.AddScoped<IUnitOfWork>(services => services.GetRequiredService<AppDbContext>());



        services.AddScoped<IAsyncEventRepository, EventRepository>();
        services.AddScoped<IAsyncBookingRepository, BookingRepository>();

        return services;
    }
}