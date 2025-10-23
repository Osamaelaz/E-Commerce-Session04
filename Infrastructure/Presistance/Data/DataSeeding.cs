using System.Text.Json;

namespace Presistance.Data
{
    public class DataSeeding(storeDbContext _dbContext) : IDataSeeding
    {
        public async Task SeedDataAsync()
        {
            try
            {
                //Any Migration Not Apply in DB ==> Apply It Now
                var pendingMigration = await _dbContext.Database.GetPendingMigrationsAsync();
                if (pendingMigration.Any())
                {
                    await _dbContext.Database.MigrateAsync();
                }
                #region Product
                if (!_dbContext.ProductBrands.Any())
                {
                    //1] Get Data By Path 
                    //I use OpenRead Instead of ReadAllText to avoid File Locking
                    //, OpenRead Return File Stream 
                    var ProductBrandsData = File.OpenRead("..\\Infrastructure\\Presistance\\Data\\DataSeed\\brands.json");
                    //2] Deserilaize For Data
                    var ProductBrands = await JsonSerializer.DeserializeAsync<List<ProductBrand>>(ProductBrandsData);
                    //3] Check Data is null or Empty (With Any())
                    if (ProductBrands is not null && ProductBrands.Any())
                        await _dbContext.ProductBrands.AddRangeAsync(ProductBrands);
                }
                if (!_dbContext.ProductTypes.Any())
                {
                    //1] Get Data By Path 
                    var ProductTypesData = File.OpenRead("..\\Infrastructure\\Presistance\\Data\\DataSeed\\types.json");
                    //2] Deserilaize For Data
                    var ProductTypes = await JsonSerializer.DeserializeAsync<List<ProductType>>(ProductTypesData);
                    //3] Check Data is null or Empty (With Any())
                    if (ProductTypes is not null && ProductTypes.Any())
                        await _dbContext.ProductTypes.AddRangeAsync(ProductTypes);
                }
                if (!_dbContext.Products.Any())
                {
                    //1] Get Data By Path 
                    var ProductsData = File.OpenRead("..\\Infrastructure\\Presistance\\Data\\DataSeed\\products.json");
                    //2]Deserilaize For Data
                    var Products = await JsonSerializer.DeserializeAsync<List<Product>>(ProductsData);
                    //3] Check Data is null or Empty (With Any())
                    if (Products is not null && Products.Any())
                        await _dbContext.Products.AddRangeAsync(Products);
                }
                #endregion

                await _dbContext.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                //Handel ex
            }

        }
    }
}
