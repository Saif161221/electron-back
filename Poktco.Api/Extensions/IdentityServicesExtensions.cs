#region All
//using Microsoft.AspNetCore.Authentication.JwtBearer;
//using Microsoft.AspNetCore.Identity;
//using Microsoft.EntityFrameworkCore;
//using Microsoft.EntityFrameworkCore.Diagnostics;
//using Microsoft.IdentityModel.Tokens;
//using Poktco.Core.Models.Identity;
//using Poktco.Repository.Data.Context;
//using System.Text;

//namespace Poktco.Api.Extensions
//{
//    public static class IdentityServicesExtensions
//    {
//        public static IServiceCollection AddIdentityServices(this IServiceCollection services, IConfiguration configuration)
//        {
//            services.AddIdentity<AppUser, IdentityRole>(options =>
//            {
//                // Password policies
//                options.Password.RequireDigit = true;
//                options.Password.RequireLowercase = true;
//                options.Password.RequireUppercase = true;
//                options.Password.RequireNonAlphanumeric = false;
//                options.Password.RequiredLength = 6;

//                // Email uniqueness
//                options.User.RequireUniqueEmail = true;
//            })
//            .AddEntityFrameworkStores<StoreContext>()
//            .AddDefaultTokenProviders();

//            var jwtSection = configuration.GetSection("JWT");
//            var key = Encoding.UTF8.GetBytes(jwtSection["Key"]!);

//            services.AddAuthentication(options =>
//            {
//                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
//                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
//            })
//            .AddJwtBearer(options =>
//            {
//                options.TokenValidationParameters = new TokenValidationParameters
//                {
//                    ValidateIssuer = true,
//                    ValidIssuer = jwtSection["ValidIssuer"],

//                    ValidateAudience = true,
//                    ValidAudience = jwtSection["ValidAudience"],

//                    ValidateLifetime = true,
//                    ClockSkew = TimeSpan.Zero,

//                    ValidateIssuerSigningKey = true,
//                    IssuerSigningKey = new SymmetricSecurityKey(key)
//                };
//            });

//            //  Database Context
//            services.AddDbContext<StoreContext>(options =>
//            {
//                options.UseSqlServer(configuration.GetConnectionString("DefaultConnection"),
//                sqlOptions => sqlOptions.UseQuerySplittingBehavior(QuerySplittingBehavior.SplitQuery));

//                options.ConfigureWarnings(warnings =>
//                  warnings.Throw(RelationalEventId.MultipleCollectionIncludeWarning));
//            });

//            services.AddMemoryCache();

//            return services;
//        }

//    }
//} 
#endregion

using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.IdentityModel.Tokens;
using Poktco.Core.Models.Identity;
using Poktco.Repository.Data.Context;
using System.Text;

namespace Poktco.Api.Extensions
{
    public static class IdentityServicesExtensions
    {
        public static IServiceCollection AddIdentityServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddIdentity<AppUser, IdentityRole>(options =>
            {
                // Password policies
                options.Password.RequireDigit = true;
                options.Password.RequireLowercase = true;
                options.Password.RequireUppercase = true;
                options.Password.RequireNonAlphanumeric = false;
                options.Password.RequiredLength = 6;

                // Email uniqueness
                options.User.RequireUniqueEmail = true;
            })
            .AddEntityFrameworkStores<StoreContext>()
            .AddDefaultTokenProviders();

            var jwtSection = configuration.GetSection("JWT");
            var key = Encoding.UTF8.GetBytes(jwtSection["Key"]!);

            services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidIssuer = jwtSection["ValidIssuer"],

                    ValidateAudience = true,
                    ValidAudience = jwtSection["ValidAudience"],

                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.Zero,

                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(key)
                };

                options.Events = new JwtBearerEvents
                {
                    OnTokenValidated = async context =>
                    {
                        var userManager = context.HttpContext.RequestServices.GetRequiredService<UserManager<AppUser>>();
                        var userId = context.Principal.FindFirst("_id")?.Value;
                        var tokenStamp = context.Principal.FindFirst("ss")?.Value;

                        if (userId != null)
                        {
                            var user = await userManager.FindByIdAsync(userId);
                            if (user == null || user.SecurityStamp != tokenStamp)
                            {
                                context.Fail("Token is no longer valid.");
                            }
                        }
                    }
                };
            });

            // Database Context
            services.AddDbContext<StoreContext>(options =>
            {
                options.UseSqlServer(
                    configuration.GetConnectionString("DefaultConnection"),
                    sqlOptions =>
                    {
                        sqlOptions.UseQuerySplittingBehavior(QuerySplittingBehavior.SplitQuery);

                        sqlOptions.EnableRetryOnFailure(
                            maxRetryCount: 5,
                            maxRetryDelay: TimeSpan.FromSeconds(10),
                            errorNumbersToAdd: null);
                    });

                options.ConfigureWarnings(warnings =>
                    warnings.Throw(RelationalEventId.MultipleCollectionIncludeWarning));
            });

            services.AddMemoryCache();

            return services;
        }
    }
}

