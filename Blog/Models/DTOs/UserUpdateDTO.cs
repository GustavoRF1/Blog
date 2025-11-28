namespace Blog.API.Models.DTOs
{
    public class UserUpdateDTO
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public string PasswordHash { get; set; }
    }
}
