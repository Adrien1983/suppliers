using Suppliers.API.Enums;
using System.ComponentModel.DataAnnotations.Schema;

namespace Suppliers.API.Models
{
    public class SupplierUser : ApplicationUser
    {
        public SupplierUser()
        {
            UserType = "Supplier";
        }

        // Foreign key to OwnerUser(AspNetUsers in data base)
        [ForeignKey("OwnerUser")]
        public string OwnerUserId { get; set; } = default!; // Owner user related with the Supplier

        // Navigation property  
        public OwnerUser? OwnerUser { get; set; }

        // Navigation property for the many-to-one relationship with PurchaseOrder
        public ICollection<PurchaseOrder>? PurchaseOrders { get; set; }

        // Navigation property for the many-to-one relationship with Bill
        public ICollection<Bill>? Bills { get; set; }

        // Navigation property for the many-to-one relationship with Payment
        public ICollection<Payment>? Payments { get; set; }

        // Navigation property for the many-to-one relationship with Reception
        public ICollection<Reception>? Receptions { get; set; }

        // One-to-one relationship with AcumaticaSupplierData
        public AcumaticaSupplierData? AcumaticaSupplierData { get; set; }
    }
}
