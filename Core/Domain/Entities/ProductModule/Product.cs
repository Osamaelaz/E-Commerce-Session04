namespace Domain.Entities.ProductModule
{
    //Download SqlServer in Presistance Layer
    //PM> Install-Package Microsoft.EntityFrameworkCore.SqlServer
    //Download Tools In where AppSetting file ==> WebAPI
    public class Product : BaseEntity<int>
    {
        public string Name { get; set; } = null!;
        public string Description { get; set; } = null!;
        public string PictureUrl { get; set; } = null!;
        public decimal Price { get; set; }

        //1-M : One  ProductType has Many Products
        public ProductType ProductType { get; set; } = null!;//Navigation Property
        public int TypeId { get; set; } //Foreign Key
        //1-M : One  ProductBrand has Many Products
        public ProductBrand ProductBrand { get; set; } = null!;//Navigation Property
        public int BrandId { get; set; } //Foreign Key

    }
}
