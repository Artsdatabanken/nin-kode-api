using System.ComponentModel;
using System.Reflection;
using System.Text.Json;
using System.Text.Json.Nodes;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace NinKode.WebApi.Filters
{
    public class EnumDescriptionSchemaFilter : ISchemaFilter, IParameterFilter
    {
        private readonly JsonSerializerOptions _jsonOptions;

        public EnumDescriptionSchemaFilter(IOptions<JsonOptions> options)
        {
            _jsonOptions = options.Value.JsonSerializerOptions;
        }

        public void Apply(IOpenApiSchema schema, SchemaFilterContext context)
        {
            var enumType = Nullable.GetUnderlyingType(context.Type) ?? context.Type;
            if (!enumType.IsEnum) return;

            var target = ResolveSchema(schema, context.SchemaRepository);
            var descriptions = DescribeValues(enumType, target);
            if (descriptions != null)
                target.Description = AppendDescription(target.Description, descriptions);
        }

        public void Apply(IOpenApiParameter parameter, ParameterFilterContext context)
        {
            var type = context.ApiParameterDescription.ModelMetadata?.ModelType;
            var enumType = type == null ? null : Nullable.GetUnderlyingType(type) ?? type;
            if (enumType?.IsEnum != true || parameter.Schema == null) return;

            var descriptions = DescribeValues(enumType, ResolveSchema(parameter.Schema, context.SchemaRepository));
            if (descriptions != null)
            {
                if (parameter is not OpenApiParameter mutableParameter)
                    throw new InvalidOperationException("Cannot document referenced enum parameter.");
                mutableParameter.Description = AppendDescription(mutableParameter.Description, descriptions);
            }
        }

        private static OpenApiSchema ResolveSchema(IOpenApiSchema schema, SchemaRepository repository) => schema switch
        {
            OpenApiSchema concrete => concrete,
            OpenApiSchemaReference reference when repository.Schemas.TryGetValue(reference.Reference.Id, out var target) && target is OpenApiSchema concrete => concrete,
            _ => throw new InvalidOperationException("Cannot resolve enum schema.")
        };

        private string DescribeValues(Type enumType, OpenApiSchema schema)
        {
            if (schema.Enum is not { Count: > 0 }) return null;

            var descriptions = enumType.GetFields(BindingFlags.Public | BindingFlags.Static)
                .Select(field => (Value: JsonSerializer.SerializeToNode(field.GetValue(null), enumType, _jsonOptions),
                    Description: field.GetCustomAttribute<DescriptionAttribute>()?.Description))
                .Where(entry => !string.IsNullOrWhiteSpace(entry.Description))
                .ToList();
            if (!descriptions.Any(entry => schema.Enum.Any(option => JsonNode.DeepEquals(option, entry.Value))))
                return null;

            var entries = schema.Enum.Select(option =>
            {
                var description = descriptions.FirstOrDefault(entry => JsonNode.DeepEquals(option, entry.Value)).Description;
                return string.IsNullOrWhiteSpace(description) ? $"- `{option}`" : $"- `{option}`: {description}";
            });
            return "<span aria-label=\"Available enum values with descriptions\">Available values:</span>\n\n" + string.Join("\n", entries);
        }

        private static string AppendDescription(string existing, string descriptions) =>
            string.IsNullOrWhiteSpace(existing) ? descriptions :
            existing.Contains("aria-label=\"Available enum values with descriptions\"", StringComparison.Ordinal) ? existing :
            $"{existing}\n\n{descriptions}";
    }
}
