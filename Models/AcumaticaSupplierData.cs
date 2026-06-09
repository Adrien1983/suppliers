using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Suppliers.API.Models
{
    public class AcumaticaSupplierData
    {
        [Key]
        public Guid AcumaticaSupplierDataId { get; set; }  // Primary key

        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        public string? AcumaticaId { get; set; } // Id of the record that comes from Acumatica 
        public string? VendorID { get; set; } // "Primary key" in the Acumatica Vendor entity
        public string? VendorName { get; set; }
        public string? Email { get; set; }
        public string? Phone1 { get; set; }
        public string? Phone1Type { get; set; }
        public string? Phone2 { get; set; }
        public string? Phone2Type { get; set; }
        public string? CurrencyID { get; set; }
        public string? TaxRegistrationID { get; set; }

        // Foreign key to SupplierUser(AspNetUsers in data base)  
        [ForeignKey("SupplierUser")]
        public string SupplierUserId { get; set; } = default!; // Supplier user related with the AcumaticaSupplierData

        // Navigation property  
        public required SupplierUser SupplierUser { get; set; }

        // One-to-one relationship with AcumaticaSupplierAddressData
        public AcumaticaSupplierAddressData? AcumaticaSupplierAddressData { get; set; }
    }
}
