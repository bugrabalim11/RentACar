namespace RentACar.MAUI.Models
{
    public class CustomerDetailDto
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string NationalIdentity { get; set; } = string.Empty;
        public int DrivingLicenseYear { get; set; }
        public string Email { get; set; } = string.Empty;
        public int TotalRentals { get; set; }
    }
}
