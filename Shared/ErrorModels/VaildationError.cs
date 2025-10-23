namespace Shared.ErrorModels
{
    public class VaildationError
    {
        public string Field { get; set; } = string.Empty;
        public IEnumerable<string> Errors { get; set; } = [];
    }
}
