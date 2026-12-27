namespace RentACar.Core.Entities.Concrete
{
    public class RefreshToken : BaseEntity, IEntity
    {
        public int UserId { get; set; }
        public User User { get; set; } = null!;
        public string TokenHash { get; set; } = null!;
        public DateTime ExpirationDate { get; set; }
        public DateTime? RevokedDate { get; set; }

        public bool IsExpired => DateTime.UtcNow >= ExpirationDate;
        public bool IsRevoked => RevokedDate != null;
        public bool IsActive => !IsRevoked && !IsExpired && !IsDeleted;
    }
}
