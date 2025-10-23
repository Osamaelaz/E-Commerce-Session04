namespace Shared.ErrorModels
{
    public class VaildationErrorResponse
    {
        public int statusCode { get; set; }
        public string ErrorMessage { get; set; } = string.Empty;
        public IEnumerable<VaildationError> Errors { get; set; } = [];
    }
}
