using DigitalHubTask.Domian.Models.RefreshTokens;
using DigitalHubTask.SharedKernel;
using Microsoft.AspNetCore.Identity;

namespace DigitalHubTask.Domian.Models.ApplicationUsers
{
    public class ApplicationUser : IdentityUser, IAuditable
    {
        public string Name { get; set; }
        public ICollection<RefreshToken>? RefreshTokens { get; set; }
        public DateTime CreatedAt { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? ModifiedAt { get; set; }
        public string? ModifiedBy { get; set; }
    }
}
