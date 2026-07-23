using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;

namespace DeviceLog.Api.Infrastructure.OpenApi;

/// <summary>
/// Configure OpenAPI documentation to support global JWT Bearer authentication in .NET 10.
/// </summary>
public class BearerSecuritySchemeTransformer : IOpenApiDocumentTransformer
{
    public Task TransformAsync(OpenApiDocument document, OpenApiDocumentTransformerContext context, CancellationToken cancellationToken)
    {
        // 1. Safe-initialize components and internal dictionaries to avoid null-reference warnings
        document.Components ??= new OpenApiComponents();
        document.Components.SecuritySchemes ??= new Dictionary<string, IOpenApiSecurityScheme>();

        // 2. Define and register the standard JWT Bearer scheme
        var securityScheme = new OpenApiSecurityScheme
        {
            Type = SecuritySchemeType.Http,
            Scheme = "bearer", // Lowercase "bearer" is standard for OpenAPI v3
            BearerFormat = "JWT",
            Description = "Enter a valid token"
        };

        document.Components.SecuritySchemes["Bearer"] = securityScheme;

        // 3. .NET 10 Syntax: Create a special reference object using the scheme key and the document
        var schemeReference = new OpenApiSecuritySchemeReference("Bearer", document);

        // 4. Fixed compilation error: Use List<string> (or C# collection syntax []) instead of string[]
        var requirements = new OpenApiSecurityRequirement
        {
            [schemeReference] = new List<string>()
        };

        // 5. Enforce the defined security requirement globally across all endpoints
        document.Security = new List<OpenApiSecurityRequirement> { requirements };

        return Task.CompletedTask;
    }
}
