using Suppliers.API.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Suppliers.API.Models
{
    public class Reception
    {
        [Key]
        public Guid ReceptionId { get; set; } //Primary key
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        public string? AcumaticaId { get; set; } // Id of the record that comes from Acumatica
        public int? RowNumber { get; set; } // Row number that comes from Acumatica
        public string? Note { get; set; }
        public string? CurrencyID { get; set; }
        public decimal? OrderTotal { get; set; }
        public DateTime? DocDate { get; set; }
        public string? DocType { get; set; }
        public string? InvoiceNbr { get; set; } // "Primary key" in the Acumatica Purchase Order entity
        public string? OrderNbr { get; set; } // "Primary key" in the Acumatica Purchase Order entity
        public DateTime? ReceiptDate { get; set; }
        public string? ReceiptNbr { get; set; }
        public string? RefNbr { get; set; }
        public decimal? UnbilledQty { get; set; }
        public string? VendorID { get; set; } // Relationship field with the Vendor entity          
        public string? Custom { get; set; }
        
        public string? FileName { get; set; } = default!;
        public string? XmlContent { get; set; }
        public bool? UploadedFromPortal { get; set; }
        public string? UploadedResult { get; set; }


        // Foreign key to SupplierUser(AspNetUsers in data base)
        [ForeignKey("SupplierUser")]
        public string SupplierUserId { get; set; } = default!; // Supplier user related with the Reception

        // Navigation property for Supplier user 
        public required SupplierUser SupplierUser { get; set; }

        // Foreign key to Purchase Order
        //[ForeignKey("PurchaseOrder")]
        //public Guid PurchaseOrderId { get; set; } // Purchase order related with the Reception

        // Navigation property for Purchase Order
        //public required PurchaseOrder PurchaseOrder { get; set; }

        // Foreign key to PurchaseOrder
        [ForeignKey("PurchaseOrder")]
        public Guid? PurchaseOrderId { get; set; } // Purchase Order related with the Reception
        // Navigation property for PurchaseOrder
        public PurchaseOrder? PurchaseOrder { get; set; }
    }
}
