namespace Suppliers.API.Features.Users.Dtos
{
    public class GetTokenResponseDto
    {
        public string Username { get; set; } = default!;
        public string Email { get; set; } = default!;
        public string Token { get; set; } = default!;
    }
}
