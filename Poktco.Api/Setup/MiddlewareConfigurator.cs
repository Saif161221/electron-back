using Poktco.Api.Extensions;
using Poktco.Api.Middlewares;

namespace Poktco.Api.Setup
{
    public static class MiddlewareConfigurator
    {
        public static void Configure(WebApplication app, IWebHostEnvironment env)
        {
            //if (env.IsDevelopment())
            //{
                app.UseSwaggerDocumentation();
            //}

            app.UseHttpsRedirection();
            //app.UseStaticFiles();
            app.UseStaticFiles(new StaticFileOptions
            {
                OnPrepareResponse = ctx =>
                {
                    ctx.Context.Response.Headers.Append(
                        "Cache-Control", "public, max-age=604800");
                }
            });

            app.UseCors("AllowFrontend");

            app.Use(async (context, next) =>
            {
                context.Response.OnStarting(() =>
                {
                    if (!context.Response.Headers.ContainsKey("Access-Control-Allow-Origin"))
                    {
                        var origin = context.Request.Headers["Origin"].FirstOrDefault();
                        if (!string.IsNullOrEmpty(origin))
                        {
                            context.Response.Headers["Access-Control-Allow-Origin"] = origin;
                            context.Response.Headers["Access-Control-Allow-Credentials"] = "true";
                        }
                    }
                    return Task.CompletedTask;
                });

                await next();
            });

            app.UseMiddleware<GlobalExceptionMiddleware>();
            app.UseAuthentication();
            app.UseAuthorization();
            app.UseCustomMiddlewares();
            app.MapControllers();
            app.MapHub<Poktco.Api.Hubs.ChatHub>("/chatHub");
        }
    }
}
