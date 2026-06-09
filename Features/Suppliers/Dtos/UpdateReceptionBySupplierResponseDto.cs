using Suppliers.API.Enums;

namespace Suppliers.API.Features.Suppliers.Dtos
{
    public class UpdateReceptionBySupplierResponseDto
    {

        public string ReceptionId { get; set; } = default!; //Primary key
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        public string? Note { get; set; }
        public string? CurrencyID { get; set; }
        public decimal? OrderTotal { get; set; }
        public DateTime? DocDate { get; set; }
        public string? DocType { get; set; }
        public string? InvoiceNbr { get; set; }
        public string? OrderNbr { get; set; } // Purchase Order
        public DateTime? ReceiptDate { get; set; }
        public string? ReceiptNbr { get; set; }
        public string? RefNbr { get; set; }
        public decimal? UnbilledQty { get; set; }
        public string? VendorID { get; set; } // Vendor          
        public string? Custom { get; set; }

        public string? FileName { get; set; } = default!;
        public string? XmlContent { get; set; }
        public bool? UploadedFromPortal { get; set; }
        public string? UploadedResult { get; set; }
    }
}
