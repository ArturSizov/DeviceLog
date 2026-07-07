using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;

namespace ProSpace.Api.Infrastructure.Swagger;

/// <summary>
/// Transformer to automatically wrap API response schemas into a unified BaseResponse structure.
/// </summary>
public class BaseResponseSchemaTransformer : IOpenApiSchemaTransformer
{
    public Task TransformAsync(OpenApiSchema schema, OpenApiSchemaTransformerContext context, CancellationToken cancellationToken)
    {
        if (context.ParameterDescription != null)
            return Task.CompletedTask;


        // 1. Get the actual C# type being processed
        var type = context.JsonTypeInfo.Type;

        // 2. Avoid wrapping types that shouldn't be wrapped (e.g., primitives, system types, or already wrapped types)
        if (type.IsPrimitive || type == typeof(string) || type == typeof(DateTime) || type.Name.StartsWith("BaseResponse"))
            return Task.CompletedTask;

        // 3. Keep the original schema properties to use them as the 'data' field inside the wrapper
        var originalProperties = schema.Properties != null
            ? new Dictionary<string, IOpenApiSchema>(schema.Properties)
            : new Dictionary<string, IOpenApiSchema>();

        // 4. Clear the top-level schema to rebuild it as the BaseResponse wrapper
        schema.Properties ??= new Dictionary<string, IOpenApiSchema>();
        schema.Properties.Clear();
        schema.Type = JsonSchemaType.Object;

        // 5. Add meta fields: 'success' (boolean)
        schema.Properties["success"] = new OpenApiSchema
        {
            Type = JsonSchemaType.Boolean,
            Description = "Indicates whether the API request was successful"
        };

        // 6. Add meta fields: 'errors' (array of strings)
        schema.Properties["errors"] = new OpenApiSchema
        {
            Type = JsonSchemaType.Array,
            Items = new OpenApiSchema { Type = JsonSchemaType.String },
            Description = "List of error messages if the request failed"
        };

        // 7. Embed the original model schema into the 'data' property
        schema.Properties["data"] = new OpenApiSchema
        {
            Type = JsonSchemaType.Object,
            Properties = originalProperties,
            Description = "The actual payload data returned by the API"
        };

        return Task.CompletedTask;
    }
}
