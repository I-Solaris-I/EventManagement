using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.SwaggerGen;
using System.ComponentModel;
using System.Reflection;
using System.Xml.Linq;

namespace EventManagement.WebApi.Filters
{
    /// <summary>
    /// EnumSchemaFilter
    /// </summary>
    public class EnumSchemaFilter : ISchemaFilter
    {
        /// <summary>
        /// Применение фильтра
        /// </summary>
        /// <param name="schema"></param>
        /// <param name="context"></param>
        public void Apply(IOpenApiSchema schema, SchemaFilterContext context)
        {
            if (!context.Type.IsEnum) return;
            if (schema is not OpenApiSchema oas) return;
            oas.Description = "Доступные значения: <br>";
            oas.Description += string.Join("<br>", Enum.GetValues(context.Type)
                    .Cast<Enum>()
                    .Select(e => $"{Convert.ToInt32(e)} ({e}){GetEnumDescription(e)}"));


        }
        private static string GetEnumDescription(Enum value)
        {
            var field = value.GetType().GetField(value.ToString());
            var attribute = field?.GetCustomAttribute<DescriptionAttribute>();
            return attribute != null ? $": {attribute.Description}" : "";
         }
    }
}
