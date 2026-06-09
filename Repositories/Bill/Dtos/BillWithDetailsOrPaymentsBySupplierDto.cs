namespace Suppliers.API.Repositories.Bill.Dtos
{
    public class BillWithDetailsOrPaymentsBySupplierDto
    {
        public Guid BillId { get; set; }
        public string ReferenceNbr { get; set; } = string.Empty;
        public string Vendor { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public DateTime? Date { get; set; }
        public string VendorRef { get; set; } = string.Empty;
        public string CurrencyID { get; set; } = string.Empty;
        public string Terms { get; set; } = string.Empty;
        public DateTime? DueDate { get; set; }
        public decimal? Amount { get; set; }
        public decimal? Balance { get; set; }
        public bool HasDetails { get; set; } // Indicates if the bill has details
        public bool HasPayments { get; set; } // Indicates if the bill has payments
    }


}
