using Domain.Entities.ProductModule;


namespace Presistance.Data.Configurations.ProductModule
{
    public class ProductConfiguration : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            //1-M : One  ProductType has Many Products
            builder.HasOne(p => p.ProductType)
                   .WithMany()
                   .HasForeignKey(p => p.TypeId);
            //1-M : One  ProductBrand has Many Products
            builder.HasOne(p => p.ProductBrand)
                   .WithMany()
                   .HasForeignKey(p => p.BrandId);
            builder.Property(p => p.Price).HasColumnType("decimal(15,2)");//default ==> 18,2
        }
    }
}
