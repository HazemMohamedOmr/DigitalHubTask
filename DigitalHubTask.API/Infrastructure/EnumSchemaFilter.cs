using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.SwaggerGen;
using System.Text.Json.Nodes;

namespace DigitalHubTask.API.Infrastructure
{
    public class EnumSchemaFilter : ISchemaFilter
    {
        public void Apply(IOpenApiSchema schema, SchemaFilterContext context)
        {
            if (schema is not OpenApiSchema openApiSchema)
                return;

            var actualType = Nullable.GetUnderlyingType(context.Type) ?? context.Type;

            if (!actualType.IsEnum)
                return;

            openApiSchema.Enum = actualType
                .GetEnumNames()
                .Select(name => JsonValue.Create(name))
                .ToList<JsonNode?>();

            openApiSchema.Type = JsonSchemaType.String;
            openApiSchema.Format = null;

            if (Nullable.GetUnderlyingType(context.Type) != null)
            {
                openApiSchema.Type |= JsonSchemaType.Null;
            }
        }
    }
}
