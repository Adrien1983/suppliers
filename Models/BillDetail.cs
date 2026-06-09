using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Suppliers.API.Models
{
    public class BillDetail
    {
        [Key]
        public Guid BillDetailId { get; set; }

        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        public string? AcumaticaId { get; set; } // Id of the record that comes from Acumatica
        public string? POOrderNbr { get; set; } // Relationship field with the Purchase Order entity
        public string? InventoryID { get; set; }
        public string? Description { get; set; }
        public decimal? Qty { get; set; }
        public string? UOM { get; set; }
        public decimal? UnitCost { get; set; }
        public decimal? Amount { get; set; }
        public string? POReceiptNbr { get; set; }

        // Foreign key to Bill
        [ForeignKey("Bill")]
        public Guid? BillId { get; set; } // Bill related with the Bill Detail
        // Navigation property for Bill
        public Bill? Bill { get; set; }

        // Foreign key to PurchaseOrder
        [ForeignKey("PurchaseOrder")]
        public Guid? PurchaseOrderId { get; set; } // Purchase Order related with the Bill Detail
        // Navigation property for PurchaseOrder
        public PurchaseOrder? PurchaseOrder { get; set; }
    }
}
