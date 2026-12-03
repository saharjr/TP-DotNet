namespace SecureAPI_JWT.Models
{
    public class TokenRequestModel
    {
        public string Email { get; set; } = string.Empty;

        public string Password { get; set; } = string.Empty;
    }
}