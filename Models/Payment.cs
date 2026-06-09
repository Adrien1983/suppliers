using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Suppliers.API.Models
{
    public class Payment
    {
        [Key]
        public Guid PaymentId { get; set; } //Primary key

        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        public string? AcumaticaId { get; set; } // Id of the record that comes from Acumatica
        public string? ReferenceNbr { get; set; } // Relationship field with Bill entity
        public string? Vendor { get; set; } // Relationship field with the Vendor entity
        public string? Type { get; set; }
        public string? Status { get; set; }
        public DateTime? ApplicationDate { get; set; }
        public string? PaymentRef { get; set; }
        public string? PaymentMethod { get; set; }
        public string? CurrencyID { get; set; }
        public string? Description { get; set; }
        public decimal? PaymentAmount { get; set; }

        // Foreign key to Bill
        [ForeignKey("Bill")]
        public Guid? BillId { get; set; } // Bill related with the Payment
        // Navigation property for Bill
        public Bill? Bill { get; set; }

        // Foreign key to SupplierUser(AspNetUsers in data base)
        [ForeignKey("SupplierUser")]
        public string SupplierUserId { get; set; } = default!; // Supplier user related with the Bill

        // Navigation property for Supplier user 
        public SupplierUser? SupplierUser { get; set; }
    }
}
