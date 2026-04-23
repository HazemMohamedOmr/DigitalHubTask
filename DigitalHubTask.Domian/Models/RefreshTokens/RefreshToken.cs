using DigitalHubTask.Domian.Models.ApplicationUsers;
using DigitalHubTask.SharedKernel;

namespace DigitalHubTask.Domian.Models.RefreshTokens
{
    public class RefreshToken : BaseEntity<Guid>
    {
        public string Token { get; set; }
        public DateTime Expires { get; set; }
        public bool IsExpired => DateTime.UtcNow >= Expires;
        public bool IsRevoked { get; set; }
        public string UserId { get; set; }
        public ApplicationUser? User { get; set; }
    }
}
