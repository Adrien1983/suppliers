namespace Suppliers.API.Features.Users.Dtos
{
    public class GetAdminResponseDto
    {
        public string UserName { get; set; } = default!;
        public string Email { get; set; } = default!;
        public string Address { get; set; } = default!;
        public string CompanyName { get; set; } = default!;
        public string PhoneNumber { get; set; } = default!;
    }
}
