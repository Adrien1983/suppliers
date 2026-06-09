namespace Suppliers.API.Features.Suppliers.Dtos
{
    public class GetPurchaseOrdersBySupplierResponseDto
    {
        public string PurchaseOrderId { get; set; } = default!;
        public string OrderNbr { get; set; } = default!;
        public string VendorID { get; set; } = default!;
        public string Type { get; set; } = default!;
        public DateTime? Date { get; set; }
        public DateTime? PromisedOn { get; set; }
        public string CurrencyID { get; set; } = default!;
        public string Status { get; set; } = default!;
        public decimal? OrderTotal { get; set; }
        public bool? HasDetails { get; set; }
        public bool? HasReceptions { get; set; }
    }
}
