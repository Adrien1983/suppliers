namespace Suppliers.API.Features.Users.Dtos
{
    public class ChangePasswordInputDto
    {
        public string Password { get; set; } = default!;
        public string? Id { get; set; } = default!;
    }
}
