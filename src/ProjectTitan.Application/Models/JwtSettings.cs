namespace ProjectTitan.Application.Models
{
    /// <summary>
    /// Configuration settings for JWT authentication.  These values are
    /// typically loaded from appsettings.json at runtime and bound via
    /// IConfiguration.
    /// </summary>
    public class JwtSettings
    {
        public string Issuer { get; set; } = string.Empty;
        public string Audience { get; set; } = string.Empty;
        public string SecretKey { get; set; } = string.Empty;
        public int ExpirationMinutes { get; set; } = 60;
    }
}