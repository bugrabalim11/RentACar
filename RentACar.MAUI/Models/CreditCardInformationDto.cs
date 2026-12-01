namespace RentACar.MAUI.Models
{
    public class CreditCardInformationDto
    {
        public string CardHolderFullName { get; set; } = null!;
        public string CardNumber { get; set; } = null!;
        public int ExpireYear { get; set; }
        public int ExpireMonth { get; set; }
        public string Cvv { get; set; } = null!;
    }
}
