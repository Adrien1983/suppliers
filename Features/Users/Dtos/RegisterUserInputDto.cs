namespace Suppliers.API.Features.Users.Dtos
{
    public class RegisterUserInputDto
    {
        public string? UserName { get; set; } = default!;
        public string? Email { get; set; } = default!;
        public string? Address { get; set; } = default!;
        public string? CompanyName { get; set; } = default!;
        public string? Rfc { get; set; } = default!;
        public string? PhoneNumber { get; set; } = default!;
        public string? Password { get; set; } = default!;
        public string? UserType { get; set; } = default!;
        public string? OwnerUserId { get; set; } = default!;
    }
}
