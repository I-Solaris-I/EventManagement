using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace EventManagement.WebApi.Filters
{
    /// <summary>
    /// Фильтр добавления замочка в методы swagger
    /// </summary>
    public class AuthorizeOperationFilter : IOperationFilter
    {
        /// <summary>
        /// Функция применения фильтра
        /// </summary>
        /// <param name="operation"></param>
        /// <param name="context"></param>
        public void Apply(OpenApiOperation operation, OperationFilterContext context)
        {
            var metadata = context.ApiDescription.ActionDescriptor.EndpointMetadata;
            var allowAnonymous = metadata.OfType<AllowAnonymousAttribute>().Any();
            if (allowAnonymous)
                return;
            var authorize = metadata
             .OfType<AuthorizeAttribute>()
             .Any();

            if (!authorize)
                return;

            operation.Security = [new OpenApiSecurityRequirement { [new OpenApiSecuritySchemeReference(JwtBearerDefaults.AuthenticationScheme, context.Document)] = [] }];
        }
    }
}
