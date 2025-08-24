namespace APIKaninii.DTOs
{
    public class TokenResponseDto
    {
        public string Token { get; set; } = string.Empty;   // JWT Token
        public DateTime Expiration { get; set; }           // Token expiry
        public string UserName { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
    }
}
