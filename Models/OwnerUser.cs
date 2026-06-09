using Suppliers.API.Enums;

namespace Suppliers.API.Models
{
    public class OwnerUser : ApplicationUser
    {
        public OwnerUser()
        {
            UserType = "Owner";
        }

        //public string? Rfc { get; set; }

        // One-to-one relationship with License
        public License? License { get; set; }

        // One-to-one relationship with AcumaticaSettings
        public AcumaticaSetting? AcumaticaSetting { get; set; }

        // Navigation property for the many-to-one relationship with SupplierUser
        public ICollection<SupplierUser>? Suppliers { get; set; }

        // Navigation property for the many-to-one relationship with AcumaticaSyncLog
        public ICollection<AcumaticaSyncLog>? AcumaticaSynchronizationLogs { get; set; }
    }
}
