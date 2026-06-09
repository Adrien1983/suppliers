namespace Suppliers.API.Features.Suppliers.Dtos
{
    public class GetBillsBySupplierResponseDto
    {
        public string BillId { get; set; } = default!;
        public string ReferenceNbr { get; set; } = default!;
        public string Vendor { get; set; } = default!;
        public string Type { get; set; } = default!;
        public string Status { get; set; } = default!;
        public DateTime? Date { get; set; }
        public string VendorRef { get; set; } = default!;
        public string CurrencyID { get; set; } = default!;
        public string Terms { get; set; } = default!;
        public DateTime? DueDate { get; set; }
        public decimal? Amount { get; set; }
        public decimal? Balance { get; set; }
        public bool? HasDetails { get; set; }
        public bool? HasPayments { get; set; }
    }
}
