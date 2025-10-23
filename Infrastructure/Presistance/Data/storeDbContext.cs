namespace Presistance.Data
{
    // when Migrate data after install tools in WebAPI 
    // in presistance Layer in Package Manager Console :
    //Add-Migration "InitailCreate" -OutputDir Data\Migrations
    public class storeDbContext(DbContextOptions<storeDbContext> options) : DbContext(options)
    {
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AssemblyReference).Assembly);
            //configs apply --> Presistance  [AssemblyReference]
        }
        #region Product Module
        public DbSet<Product> Products { get; set; }
        public DbSet<ProductType> ProductTypes { get; set; }
        public DbSet<ProductBrand> ProductBrands { get; set; }

        #endregion

    }
}
