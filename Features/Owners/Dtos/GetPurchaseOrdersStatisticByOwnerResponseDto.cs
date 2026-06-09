namespace Suppliers.API.Features.Owners.Dtos
{
    public class GetPurchaseOrdersStatisticByOwnerResponseDto
    {
        public int PurchaseOrdersCount { get; set; }
        public int ClosedPurchaseOrdersCount { get; set; }
        public int OpenPurchaseOrdersCount { get; set; }
        public int CompletedPurchaseOrdersCount { get; set; }
        public int CanceledPurchaseOrdersCount { get; set; }
    }
}
