using Suppliers.API.Enums;

namespace Suppliers.API.Features.Licenses.Dtos
{
    public class GetLicenseResponseDto
    {
        public DateTime ValidFrom { get; set; }
        public  DateTime ValidUntil { get; set; }
        public string Status { get; set; } = default!;
        public string OwnerUserId { get; set; } = default!;  // ID of the Owner associated with this license
        public string OwnerUserName { get; set; } = default!; // User name of the Owner associated with this license
        public string LicenseId { get; set; } = default!;  // ID of the license
        public int? DaysUntilExpiration { get; set; }
    }
}
