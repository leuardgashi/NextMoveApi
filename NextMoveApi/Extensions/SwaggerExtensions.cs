using Microsoft.OpenApi.Models;

namespace NextMoveApi.Extensions
{
    public static class SwaggerExtensions
    {
        public static IServiceCollection AddSwaggerWithJwt(this IServiceCollection services)
        {
            services.AddSwaggerGen(options =>
            {
                options.SwaggerDoc("v1", new OpenApiInfo { Title = "NextMove API", Version = "v1" });

                var securityScheme = new OpenApiSecurityScheme
                {
                    In          = ParameterLocation.Header,
                    Description = "Enter your JWT token",
                    Name        = "Authorization",
                    Type        = SecuritySchemeType.Http,
                    BearerFormat = "JWT",
                    Scheme      = "Bearer",
                    Reference   = new OpenApiReference
                    {
                        Type = ReferenceType.SecurityScheme,
                        Id   = "Bearer"
                    }
                };

                options.AddSecurityDefinition("Bearer", securityScheme);
                options.AddSecurityRequirement(new OpenApiSecurityRequirement
                {
                    { securityScheme, Array.Empty<string>() }
                });
            });

            return services;
        }
    }
}
