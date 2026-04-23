namespace DigitalHubTask.Application.DTOs
{
    public class AuthResponseDto
    {
        public bool IsAuthenticated { get; set; }
        public bool IsLocked { get; set; }
        public string? Name { get; set; }
        public string Email { get; set; }
        public List<string>? Roles { get; set; }
        public string? Token { get; set; }
        public DateTime TokenExpiresOn { get; set; }
        public string? RefreshToken { get; set; }
        public DateTime RefreshTokenExpiresOn { get; set; }
    }
}
