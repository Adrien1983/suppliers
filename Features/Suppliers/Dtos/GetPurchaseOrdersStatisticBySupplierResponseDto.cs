namespace Suppliers.API.Features.Suppliers.Dtos
{
    public class GetPurchaseOrdersStatisticBySupplierResponseDto
    {
        public int PurchaseOrdersCount { get; set; }
        public int ClosedPurchaseOrdersCount { get; set; }
        public int OpenPurchaseOrdersCount { get; set; }
        public int CompletedPurchaseOrdersCount { get; set; }
        public int CanceledPurchaseOrdersCount { get; set; }
    }
}
