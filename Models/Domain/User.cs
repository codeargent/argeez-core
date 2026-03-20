namespace Argeez.Models.Domain
{
    public class User
    {
        public required int Id { get; set; }
        public string Email { get; set; } = "";
        public string Name { get; set; } = "";
        public string Provider { get; set; } = "";
        public string ProviderId { get; set; } = "";
        public UserRole Role { get; set; } = UserRole.Admin;
    }

    public enum UserRole
    {
        User = 0,
        Admin = 1
    }
}
