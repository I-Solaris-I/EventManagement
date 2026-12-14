
using EventManagement.Application;
using EventManagement.Infrastructure;
using EventManagement.Infrastructure.Persistence;
using EventManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi;
using System.Reflection;
using EventManagement.Application.DTOs;
using EventManagement.WebApi.Filters;
using EventManagement.WebApi.Services;
using EventManagement.WebApi.Middlewares;

var builder = WebApplication.CreateBuilder(args);
builder.Host.UseDefaultServiceProvider(options =>
{
    //Включаем проверку подключаемых зависимостей на цикличность, неверное использование жизненного цикла
    if (builder.Environment.IsDevelopment())
    {
        options.ValidateOnBuild = true;
        options.ValidateScopes = true;
    }
});
// Add services to the container.
// Толлько для минимальных API
builder.Services.AddEndpointsApiExplorer();
// Стандартизация ответов
builder.Services.AddProblemDetails();

builder.Services.AddSwaggerGen(opt =>
{
    opt.SwaggerDoc("v1", new OpenApiInfo { Title = "EventManagement API", Version = "v1" });
    opt.IncludeXmlComments(Path.Combine(AppContext.BaseDirectory, $"{Assembly.GetExecutingAssembly().GetName().Name}.xml"));
    opt.IncludeXmlComments(Path.Combine(AppContext.BaseDirectory, $"{Assembly.GetAssembly(typeof(BookingStatus))!.GetName().Name}.xml"));
    opt.IncludeXmlComments(Path.Combine(AppContext.BaseDirectory, $"{Assembly.GetAssembly(typeof(BookingDTO))!.GetName().Name}.xml"));


});

builder.Services.AddControllers(options =>
{
    //Глобально подключаем фильтр бизнес-исключений
    options.Filters.Add<BusinessExceptionFilter>();
})
    .ConfigureApiBehaviorOptions(options =>
{
    options.SuppressModelStateInvalidFilter = false;
});
builder.Services.AddHostedService<BookingBackgroundService>();

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);


var app = builder.Build();

// Configure the HTTP request pipeline.

app.UseSwagger();
app.UseSwaggerUI();

app.UseGlobalExceptionHandling();
if (!app.Environment.IsDevelopment())
{
    app.UseStatusCodePages();
    app.UseHttpsRedirection();
}
app.UseRouting();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();
}

app.MapControllers();

app.Run();
// Не удалять! Без этого тесты не будут работать корректно
/// <summary>
/// Program
/// </summary>
public partial class Program { }

