namespace RentACar.MAUI.Models
{
    /// <summary>
    /// Web API'den dönen veri taşımayan standart IResult (Success, Message) yapısını karşılar.
    /// </summary>
    public class ApiResponse
    {
        public bool Success { get; set; }
        public string? Message { get; set; }
    }

    /// <summary>
    /// Web API'den dönen veri taşıyan standart IDataResult (Data, Success, Message) yapısını karşılar.
    /// </summary>
    public class ApiResponse<T> : ApiResponse
    {
        public T? Data { get; set; }
    }
}
