namespace Shared.Dtos.Product
{
    public record BrandResultDto
    {
        public int Id { set; get; }
        public string Name { set; get; } = string.Empty;
    }
}
