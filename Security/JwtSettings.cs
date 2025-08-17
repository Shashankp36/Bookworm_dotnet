namespace Bookworm.Security
{
    public class JwtSettings
    {
        public string Secret { get; set; } = null!; // in appsettings.json
        public int AccessTokenExpirationMinutes { get; set; } = 60 * 24; // 1 day default
        public int RefreshTokenExpirationDays { get; set; } = 7;
        public string Issuer { get; set; } = "bookworm";
        public string Audience { get; set; } = "bookworm_clients";
    }
}
