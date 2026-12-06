namespace RentACar.MAUI.Models
{
    public class ErrorDetails
    {
        public string Message { get; set; } = null!;
        public int StatusCode { get; set; }
        public IEnumerable<string>? ValidationErrors { get; set; }
    }
}
