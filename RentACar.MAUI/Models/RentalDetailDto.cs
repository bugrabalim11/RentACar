namespace RentACar.MAUI.Models
{
    public class RentalDetailDto
    {
        public int Id { get; set; }
        public DateTime RentDate { get; set; }
        public DateTime? ReturnDate { get; set; }
        public string BrandName { get; set; } = string.Empty;
        public string ModelName { get; set; } = string.Empty;
        public decimal DailyPrice { get; set; }
        public string Plate { get; set; } = string.Empty;
        public int MinDrivingExperience { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PickUpOfficeName { get; set; } = string.Empty;
        public string DropOffOfficeName { get; set; } = string.Empty;
        public int CarId { get; set; }
        public int CustomerId { get; set; }
        public int PickUpOfficeId { get; set; }
        public int DropOffOfficeId { get; set; }
        public decimal TotalAmount { get; set; }
    }
}
