namespace ApiMainProject.DTO
{
    public class UserSignUpDto
    {
        public string? Username { get; set; }
        public string? Email { get; set; }
        public string? Password { get; set; }
        public string? Role { get; set; } // e.g., "Admin", "User"
    }
}
