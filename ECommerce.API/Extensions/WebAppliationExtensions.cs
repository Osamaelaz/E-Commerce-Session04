using ECommerce.API.MiddleWare;

namespace ECommerce.API.Extensions
{
    public static class WebAppliationExtensions
    {
        public static async Task<WebApplication> SeedDatabaseAsync(this WebApplication app)
        {
            // Work Before First Request 
            using var scope = app.Services.CreateScope();
            var objOfDataSeeding = scope.ServiceProvider.GetRequiredService<Domain.Contracts.IDataSeeding>();
            await objOfDataSeeding.SeedDataAsync();
            return app;
        }

        public static WebApplication UseExpectionHandlingMiddleware(this WebApplication app)
        {
            app.UseMiddleware<GlobalExpectionHandlingMiddleware>();
            return app;
        }
        public static WebApplication UseSwaggerMiddleware(this WebApplication app)
        {
            app.UseSwagger();//Middleware
            app.UseSwaggerUI();//Middleware
            return app;
        }

    }
}
