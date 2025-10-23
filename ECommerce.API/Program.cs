using ECommerce.API.Extensions;
namespace ECommerce.API
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            #region DI Container
            var builder = WebApplication.CreateBuilder(args);

            //Web API Services
            builder.Services.AddWebApiServices();

            //Infrastructure Services
            builder.Services.AddInfrastructureServices(builder.Configuration);

            //Core Services
            builder.Services.AddCoreServices();
            #endregion

            #region PipleLine  - Middlewares
            var app = builder.Build();
            // Work Before First Request 
            await app.SeedDatabaseAsync();

            //Middleware for Global Expection Handling
            app.UseExpectionHandlingMiddleware();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwaggerMiddleware();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();
            app.MapControllers();

            app.Run();
            #endregion
        }
    }
}
