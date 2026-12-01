namespace RentACar.MAUI.Models
{
    public class RentalCreateDto
    {
        public int CarId { get; set; }
        public int PickUpOfficeId { get; set; }
        public int DropOffOfficeId { get; set; }
        public DateTime RentDate { get; set; }
        public DateTime? ReturnDate { get; set; }
        public CreditCardInformationDto CreditCardInformation { get; set; } = null!;
    }
}
