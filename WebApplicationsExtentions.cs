using E_commerce.Domain.Contracts;

namespace E_Commerce.API
{
    public static class WebApplicationsExtentions   
    {
        public static async Task<WebApplication> SeedDataAsync(this WebApplication app, CancellationToken ct = default)
        {
            //unmanaged
            using var scope = app.Services.CreateScope();
            var seeders = scope.ServiceProvider.GetRequiredKeyedService<IDataSeeder>("Catalog");

            await seeders.SeedDataAsync(ct);
            return app;

        }
    }
}
