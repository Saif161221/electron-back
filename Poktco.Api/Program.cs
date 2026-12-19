using Poktco.Api.Setup;
using Poktco.Repository.Data.Context;
using Poktco.Repository.Data.Seed;
using QuestPDF.Infrastructure;

public class Program
{
    public static async Task Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        ServiceConfigurator.Configure(builder.Services, builder.Configuration);


        var app = builder.Build();
        QuestPDF.Settings.License = LicenseType.Community;


        using (var scope = app.Services.CreateScope())
        {
            var services = scope.ServiceProvider;

            await SeedRolesInitializer.SeedRolesAsync(services);
            await SeedAdminInitializer.SeedAdminAsync(services);

            var context = services.GetRequiredService<StoreContext>();
            var logger = services.GetRequiredService<ILogger<Program>>();
            await DataSeeder.SeedAllAsync(context, logger);
        }

        var imagesPath = Path.Combine(builder.Environment.WebRootPath, "Images");
        if (!Directory.Exists(imagesPath))
        {
            Directory.CreateDirectory(imagesPath);
        }

        MiddlewareConfigurator.Configure(app, builder.Environment);

        app.Run();
    }
}