namespace RentACar.MAUI.Models
{
    public class UserResultDto
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public int OperationClaimId { get; set; }
    }
}
