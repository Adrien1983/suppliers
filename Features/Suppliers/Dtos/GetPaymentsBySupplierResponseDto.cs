namespace Suppliers.API.Features.Suppliers.Dtos
{
    public class GetPaymentsBySupplierResponseDto
    {
        public string PaymentId { get; set; } = default!;
        public string ReferenceNbr { get; set; } = default!;
        public string Vendor { get; set; } = default!;
        public string Type { get; set; } = default!;
        public string Status { get; set; } = default!;
        public DateTime? ApplicationDate { get; set; }
        public string? PaymentRef { get; set; } = default!;
        public string? PaymentMethod { get; set; } = default!;
        public string? CurrencyID { get; set; } = default!;
        public string? Description { get; set; } = default!;
        public decimal? PaymentAmount { get; set; }
        public string BillId { get; set; } = default!;
    }
}
