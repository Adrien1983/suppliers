using Suppliers.API.Enums;

namespace Suppliers.API.Features.Users.Dtos
{
    public class UpdateUserResponseDto
    {
        public string? UserName { get; set; }
        public string? Email { get; set; }
        public string? Address { get; set; }
        public string? CompanyName { get; set; }
        public string? Rfc { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Password { get; set; } = default!;
        public string? UserType { get; set; }
        public string? Id { get; set; }
        public string LicenseId { get; set; } = default!;
        public string AcumaticaSettingId { get; set; } = default!;
    }
}
