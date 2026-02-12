using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;
using Microsoft.OpenApi;

namespace Jbfarmhubbend.Extensions
{
    public static class OpenApiExtensions
    {
        public static IServiceCollection AddApiDocumentation(this IServiceCollection services)
        {
            services.AddOpenApi(options =>
            {
                options.AddDocumentTransformer((document, context, cancellationToken) =>
                {
                    var components = document.Components ??= new OpenApiComponents();
                    
                    var scheme = new OpenApiSecurityScheme
                    {
                        Type = SecuritySchemeType.Http,
                        Scheme = "Bearer",
                        BearerFormat = "JWT",
                        In = ParameterLocation.Header,
                        Description = "Paste ONLY your JWT token value. The 'Bearer' prefix will be added automatically."
                    };

                    components.SecuritySchemes ??= new Dictionary<string, IOpenApiSecurityScheme>();
                    components.SecuritySchemes["Bearer"] = scheme;

                    var schemeReference = new OpenApiSecuritySchemeReference("Bearer", document);
                    document.Security ??= new List<OpenApiSecurityRequirement>();
                    document.Security.Add(new OpenApiSecurityRequirement
                    {
                        { schemeReference, new List<string>() }
                    });

                    return Task.CompletedTask;
                });
            });

            return services;
        }
    }
}
