namespace Suppliers.API.Repositories.PurchaseOrder.Dtos
{
    public class PurchaseOrderWithDetailsOrReceptionsBySupplierDto
    {
        public Guid PurchaseOrderId { get; set; }
        public string OrderNbr { get; set; }
        public string VendorID { get; set; }
        public string Type { get; set; }
        public DateTime? Date { get; set; }
        public DateTime? PromisedOn { get; set; }
        public string CurrencyID { get; set; }
        public string Status { get; set; }
        public decimal? OrderTotal { get; set; }
        public bool HasDetails { get; set; }
        public bool HasReceptions { get; set; }
    }
}
