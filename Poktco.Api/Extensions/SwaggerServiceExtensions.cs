using Microsoft.OpenApi.Models;

namespace Poktco.Api.Extensions
{
    public static class SwaggerServiceExtensions
    {
        public static IServiceCollection AddSwaggerDocumentation(this IServiceCollection services)
        {
            try
            {
                services.AddSwaggerGen(options =>
                {
                    options.SwaggerDoc("v1", new OpenApiInfo
                    {
                        Title = "Poktco E-commerce API",
                        Version = "v1",
                        Description = "API for managing the Poktco e-commerce platform, including products, orders, users, and authentication."
                    });

                    // JWT Authentication setup
                    var securityScheme = new OpenApiSecurityScheme
                    {
                        Name = "Authorization",
                        Description = "Enter JWT Bearer token in the format: Bearer {token}",
                        In = ParameterLocation.Header,
                        Type = SecuritySchemeType.Http,
                        Scheme = "bearer",
                        BearerFormat = "JWT",
                        Reference = new OpenApiReference
                        {
                            Type = ReferenceType.SecurityScheme,
                            Id = "Bearer"
                        }
                    };

                    options.AddSecurityDefinition("Bearer", securityScheme);

                    options.AddSecurityRequirement(new OpenApiSecurityRequirement
                    {
                        {
                            securityScheme,
                            new[] { "Bearer" }
                        }
                    });
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine("⚠️ Swagger Generation Failed: " + ex.Message);
                // لو حابب تكتب اللوج في ملف خارجي أو service logging أضفه هنا
            }

            return services;
        }

        public static IApplicationBuilder UseSwaggerDocumentation(this IApplicationBuilder app)
        {
            app.UseSwagger();

            app.UseSwaggerUI(c =>
            {
                c.SwaggerEndpoint("/swagger/v1/swagger.json", "Poktco E-commerce API V1");
                c.RoutePrefix = string.Empty;
                c.DocumentTitle = "Poktco API Docs";
            });

            return app;
        }
    }
}
