namespace Shared.Dtos.Product
{
    //Record :
    //1. ImmutableType 
    //2. ValueBasedEquality: Not ReferenceBasedEquality
    public record ProductResultDto
    {
        public int Id { set; get; }
        public string Name { set; get; } = string.Empty;
        public string Description { set; get; } = string.Empty;
        public decimal Price { set; get; }
        public string PictureUrl { set; get; } = string.Empty;
        public string ProductType { set; get; } = string.Empty;
        public string ProductBrand { set; get; } = string.Empty;
    }
}
