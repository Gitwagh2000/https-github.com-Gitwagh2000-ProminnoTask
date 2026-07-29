namespace Prominno.Application.DTOs.Auth
{
    public class LoginResponseDto
    {
        public string AccessToken { get; set; }

        public string Role { get; set; }

        public string Name { get; set; }

        public string Email { get; set; }
    }
}
