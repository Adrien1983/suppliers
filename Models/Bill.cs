using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Suppliers.API.Models
{
    public class Bill
    {
        [Key]
        public Guid BillId { get; set; }

        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        public string? AcumaticaId { get; set; } // Id of the record that comes from Acumatica
        public string? ReferenceNbr { get; set; } // "Primary key" in the Acumatica Bill entity
        public string? Vendor { get; set; } // Relationship field with the Vendor entity
        public string? Type { get; set; }
        public string? Status { get; set; }
        public DateTime? Date { get; set; }
        public string? VendorRef { get; set; }
        public string? CurrencyID { get; set; }
        public string? Terms { get; set; }
        public DateTime? DueDate { get; set; }
        public decimal? Amount { get; set; }
        public decimal? Balance { get; set; }

        // Foreign key to SupplierUser(AspNetUsers in data base)
        [ForeignKey("SupplierUser")]
        public string SupplierUserId { get; set; } = default!; // Supplier user related with the Bill

        // Navigation property for Supplier user 
        public SupplierUser? SupplierUser { get; set; }

        // Navigation property for BillDetails
        public ICollection<BillDetail>? BillDetails { get; set; }

        // Navigation property for Payments
        public ICollection<Payment>? Payments { get; set; }
    }
}
