using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Suppliers.API.Models
{
    public class AcumaticaSupplierAddressData
    {
        [Key]
        public Guid AcumaticaSupplierAddressDataId { get; set; }  // Primary key

        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        //Address fields
        public string? Country { get; set; } // ?
        public string? State { get; set; } // ?
        public string? City { get; set; } // ?
        public string? Municipality { get; set; } // ?
        public string? Cologne { get; set; } // ?
        public string? Street { get; set; } // ?
        public string? InteriorNumber { get; set; } // ?
        public string? OuterNumber { get; set; } // ?
        public string? PostalCode { get; set; } // ?
        
        // Foreign key to AcumaticaSupplierData
        [ForeignKey("AcumaticaSupplierData")]
        public Guid? AcumaticaSupplierDataId { get; set; } // AcumaticaSupplierData related with the AcumaticaSupplierAddressData

        // Navigation property  
        public AcumaticaSupplierData? AcumaticaSupplierData { get; set; }
    }
}
