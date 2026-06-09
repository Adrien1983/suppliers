namespace Suppliers.API.Features.Users.Dtos
{
    public class GetTokenInputDto
    {
        public string Email { get; set; } = default!;
        public string Password { get; set; } = default!;
    }
}
