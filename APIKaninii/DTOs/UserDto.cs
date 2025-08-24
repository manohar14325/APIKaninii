namespace APIKaninii.DTOs
{
    public class UserDto
    {
        public int Id { get; set; }          // For returning User Id
        public string UserName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Role { get; set; } = "Donor"; // Default role
    }
}
