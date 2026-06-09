using Suppliers.API.Enums;

namespace Suppliers.API.Features.Users.Dtos
{
    public class GetOwnerLicenseResponseDto
    {
        public DateTime? ValidFrom { get; set; }
        public  DateTime? ValidUntil { get; set; }
        public string? Status { get; set; }
        public int? DaysUntilExpiration { get; set; }
    }
}
