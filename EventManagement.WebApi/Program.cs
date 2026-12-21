
using EventManagement.Application;
using EventManagement.Application.DTOs;
using EventManagement.Domain.Entities;
using EventManagement.Infrastructure;
using EventManagement.Infrastructure.Models;
using EventManagement.Infrastructure.Persistence;
using EventManagement.WebApi.Filters;
using EventManagement.WebApi.Middlewares;
using EventManagement.WebApi.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using System.Reflection;
using System.Text;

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

builder.Services.AddRouting(options => options.LowercaseUrls = true);
builder.Services.AddSwaggerGen(opt =>
{
    opt.SwaggerDoc("v1", new OpenApiInfo { Title = "EventManagement API", Version = "v1" });
    opt.IncludeXmlComments(Path.Combine(AppContext.BaseDirectory, $"{Assembly.GetExecutingAssembly().GetName().Name}.xml"));
    opt.IncludeXmlComments(Path.Combine(AppContext.BaseDirectory, $"{Assembly.GetAssembly(typeof(BookingStatus))!.GetName().Name}.xml"));
    opt.IncludeXmlComments(Path.Combine(AppContext.BaseDirectory, $"{Assembly.GetAssembly(typeof(BookingDTO))!.GetName().Name}.xml"));

    opt.AddSecurityDefinition(JwtBearerDefaults.AuthenticationScheme, new OpenApiSecurityScheme
    {

        Name = "Authorization",
        Description = "Введите Jwt - токен",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.Http,
        Scheme = JwtBearerDefaults.AuthenticationScheme,
        BearerFormat = "Jwt"
    });
     opt.OperationFilter<AuthorizeOperationFilter>();
    opt.SchemaFilter<EnumSchemaFilter>();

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
builder.Services.AddOptions<JwtOptions>().BindConfiguration("JwtOptions");

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(JwtBearerDefaults.AuthenticationScheme, (options) =>
{
    var jwtSection = builder.Configuration.GetSection("JwtOptions");

    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidIssuer = jwtSection["Issuer"],
        ValidateAudience = true,
        ValidAudience = jwtSection["Audience"],
        ValidateLifetime = true,
        ClockSkew = TimeSpan.Zero,
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(Convert.FromBase64String(jwtSection["SecretKey"]!))

    };

});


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

app.UseAuthentication();
app.UseAuthorization();


app.MapControllers();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();
}

app.Run();
// Не удалять! Без этого тесты не будут работать корректно
/// <summary>
/// Program
/// </summary>
public partial class Program { }

