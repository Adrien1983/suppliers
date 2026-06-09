using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Suppliers.API.Models
{
    public class PurchaseOrderDetail
    {
        [Key]
        public Guid PurchaseOrderDetailId { get; set; } // Primary key

        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        public string? AcumaticaId { get; set; } // Id of the record that comes from Acumatica
        public string? InventoryId { get; set; }
        public string? LineDescription { get; set; }
        public string? UOM { get; set; }
        public decimal? OrderedQty { get; set; }
        public decimal? QtyOnReceipts { get; set; }
        public decimal? UnitCost { get; set; }
        public decimal? Amount { get; set; }
        public DateTime? Promised { get; set; }

        // Foreign key to Purchase Order
        [ForeignKey("PurchaseOrder")]
        public Guid? PurchaseOrderId { get; set; } // Purchase order related with the Purchase Order detail

        // Navigation property for Purchase Order
        public PurchaseOrder? PurchaseOrder { get; set; }
    }
}
