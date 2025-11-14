using Microsoft.AspNetCore.Mvc.Versioning;
using Microsoft.OpenApi.Models;
using API.Constants;
using Microsoft.AspNetCore.Mvc.ApiExplorer;


namespace API.DependencyInjection;

public static class DependencyInjection
{
    public static IServiceCollection ConfigureSwaggerDoc(this IServiceCollection services)
    {
        // Configure API versioning (use your extension method)
        services.ConfigureAPIVersioning();

        // Configure Swagger for multiple versions
        var provider = services.BuildServiceProvider().GetRequiredService<IApiVersionDescriptionProvider>();

        services.AddSwaggerGen(setup =>
        {
            // Generate a Swagger document for each API version
            foreach (var description in provider.ApiVersionDescriptions)
            {
                setup.SwaggerDoc(description.GroupName, new OpenApiInfo
                {
                    Title = "Afrigo Card Wrapper API",
                    Version = description.ApiVersion.ToString()
                });
            }

            setup.AddSecurityDefinition(AuthConstant.DefaultScheme, new OpenApiSecurityScheme
            {
                In = ParameterLocation.Header,
                Name = AuthConstant.ApiKeyHeaderName,
                Type = SecuritySchemeType.ApiKey
            });
            setup.AddSecurityRequirement(new OpenApiSecurityRequirement
            {
    {
        new OpenApiSecurityScheme
        {
            Reference = new OpenApiReference
            {
                Type = ReferenceType.SecurityScheme,
                Id = AuthConstant.DefaultScheme
            }
        },
        Array.Empty<string>()
    }
            });
            // setup.SchemaFilter<EnumSchemaFilter>();
            // setup.SchemaFilter<HideIdPropertySchemaFilter>();
        });



        return services;
    }

    public static IServiceCollection ConfigureAPIVersioning(this IServiceCollection services)
    {
        services.AddApiVersioning(opt =>
                {
                    opt.DefaultApiVersion = new Microsoft.AspNetCore.Mvc.ApiVersion(1, 0);
                    opt.AssumeDefaultVersionWhenUnspecified = true;
                    opt.ApiVersionReader = ApiVersionReader.Combine(
                        new UrlSegmentApiVersionReader(),
                        new QueryStringApiVersionReader("version"),
                        new HeaderApiVersionReader("X-Version")
                    );
                });

        services.AddVersionedApiExplorer(setup =>
                {
                    setup.GroupNameFormat = "'v'VVV";
                    setup.SubstituteApiVersionInUrl = true;
                });

        return services;
    }

    public static WebApplication ProtectSwaggerWithPassword(this WebApplication app)
    {
        app.Use(async (context, next) =>
        {
            // Check if request is for swagger or swagger-related resources
            if (context.Request.Path.StartsWithSegments("/swagger") ||
                context.Request.Path.StartsWithSegments("/swagger-ui") ||
                (context.Request.Path.Value?.Contains("swagger") == true))
            {
                string? authHeader = context.Request.Headers["Authorization"];
                if (authHeader != null && authHeader.StartsWith("Basic ", StringComparison.OrdinalIgnoreCase))
                {
                    var encodedCredentials = authHeader.Substring("Basic ".Length).Trim();
                    var decodedCredentials = System.Text.Encoding.UTF8.GetString(Convert.FromBase64String(encodedCredentials));
                    var credentials = decodedCredentials.Split(':', 2);

                    if (credentials.Length == 2)
                    {
                        var username = credentials[0];
                        var password = credentials[1];

                        // Get credentials from configuration
                        var configUsername = context.RequestServices.GetRequiredService<IConfiguration>()["Swagger:Username"] ?? "EmbedlyAdmin";
                        var configPassword = context.RequestServices.GetRequiredService<IConfiguration>()["Swagger:Password"] ?? "EmbedlyUser@2025";

                        if (username == configUsername && password == configPassword)
                        {
                            await next();
                            return;
                        }
                    }
                }

                // Always challenge for authentication on swagger paths
                context.Response.StatusCode = 401;
                context.Response.Headers["WWW-Authenticate"] = "Basic realm=\"Swagger UI\"";
                context.Response.Headers["Cache-Control"] = "no-cache, no-store, must-revalidate";
                context.Response.Headers["Pragma"] = "no-cache";
                context.Response.Headers["Expires"] = "0";
                await context.Response.WriteAsync("Swagger UI requires authentication.");
                return;
            }

            await next();
        });
        return app;
    }
}


