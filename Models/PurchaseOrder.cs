using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Suppliers.API.Models
{
    public class PurchaseOrder
    {
        [Key]
        public Guid PurchaseOrderId { get; set; } // Primary key

        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        public string? AcumaticaId { get; set; } // Id of the record that comes from Acumatica
        public string? OrderNbr { get; set; } // "Primary key" in the Acumatica Purchase Order entity
        public string? VendorID { get; set; } // Relationship field with the Vendor entity
        public string? Type { get; set; }
        public DateTime? Date { get; set; }
        public DateTime? PromisedOn { get; set; }
        public string? CurrencyID { get; set; }
        public string? Status { get; set; }
        public decimal? OrderTotal { get; set; }

        // Foreign key to SupplierUser(AspNetUsers in data base)
        [ForeignKey("SupplierUser")]
        public string SupplierUserId { get; set; } = default!; // Supplier user related with the Purchase Order

        // Navigation property for Supplier user 
        public SupplierUser? SupplierUser { get; set; }

        // Navigation property for Bills (Should be removed?)
        //public ICollection<Bill>? Bills { get; set; }

        // Navigation property for BillDetails
        public ICollection<BillDetail>? BillDetails { get; set; }

        // Navigation property for PurchaseOrderDetails
        public ICollection<PurchaseOrderDetail>? PurchaseOrderDetails { get; set; }

        // Navigation property for Receptions
        public ICollection<Reception>? Receptions { get; set; }
    }
}
