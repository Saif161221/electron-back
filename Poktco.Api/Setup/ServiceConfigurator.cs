using Poktco.Api.Extensions;
using Poktco.Api.Filters;
using Poktco.Core.Models.Account;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;


namespace Poktco.Api.Setup
{
    public static class ServiceConfigurator
    {
        public static void Configure(IServiceCollection services, IConfiguration configuration)
        {
            services.AddControllers(options =>
            {
                options.Filters.Add<ValidationFilter>();
            })
            .AddNewtonsoftJson();

            // To Show names of Enums in Swagger instead of numbers
            services.AddControllers(options =>
            {
                options.Filters.Add<ValidationFilter>();
            })
            .AddJsonOptions(opt =>
            {
                opt.JsonSerializerOptions.Converters.Add(new System.Text.Json.Serialization.JsonStringEnumConverter());
            })
            .AddNewtonsoftJson();



            services.AddEndpointsApiExplorer();
            services.AddSwaggerDocumentation();

            //  Add Identity & JWT + DbContext
            services.AddIdentityServices(configuration);
            //  Add DI for Application Services (Repositories, Helpers...)
            services.AddApplicationServices(configuration);

            //  FluentValidation registration
            services.AddFluentValidationServices();

            //  Mail settings configuration
            services.Configure<MailSettings>(configuration.GetSection(nameof(MailSettings)));

            //  CORS policy registration
            //services.AddCors(options =>
            //{
            //    options.AddPolicy("AllowFrontend", policy =>
            //    {
            //        policy.WithOrigins("http://localhost:5173") 
            //              .AllowAnyHeader()
            //              .AllowAnyMethod();
            //    });
            //});

            services.AddSignalR();

            services.AddCors(options =>
            {
                options.AddPolicy("AllowFrontend", policy =>
                {
                    policy.SetIsOriginAllowed(_ => true)
                          .AllowAnyHeader()
                          .AllowAnyMethod()
                          .AllowCredentials();
                });
            });
        }
    }
}

