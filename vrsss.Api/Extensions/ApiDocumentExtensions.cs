using Microsoft.OpenApi;

namespace vrsss.Api.Extensions;

/// <summary>The description of the endpoints that Swagger shows. Program.cs turns the page itself on.</summary>
public static class ApiDocumentExtensions
{
    private const string BearerScheme = "Bearer";

    /// <summary>Describes the endpoints, with a place to paste the token of a sign-in.</summary>
    public static IServiceCollection AddApiDocument(this IServiceCollection services) =>
        services.AddOpenApi(options => options.AddDocumentTransformer((document, _, _) =>
        {
            document.Info.Title = "VRSSS API";
            document.Components ??= new OpenApiComponents();
            document.Components.SecuritySchemes = new Dictionary<string, IOpenApiSecurityScheme>
            {
                [BearerScheme] = new OpenApiSecurityScheme { Type = SecuritySchemeType.Http, Scheme = "bearer", BearerFormat = "JWT" }
            };
            document.Security = [new OpenApiSecurityRequirement { [new OpenApiSecuritySchemeReference(BearerScheme, document)] = [] }];
            return Task.CompletedTask;
        }));
}
