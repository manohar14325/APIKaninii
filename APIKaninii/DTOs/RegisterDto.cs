namespace APIKaninii.DTOs
{
    public class RegisterDto
    {
        public string UserName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;  // Plain password for input
        public string Role { get; set; } = "Donor"; // Admin, Donor, Volunteer
    }
}
