namespace Suppliers.API.Features.Suppliers.Dtos
{
    public class GetPurchaseOrderDetailsBySupplierResponseDto
    {
        public string PurchaseOrderDetailId { get; set; } = default!;
        public string InventoryId { get; set; } = default!;
        public string LineDescription { get; set; } = default!;
        public string UOM { get; set; } = default!;
        public decimal? OrderedQty { get; set; }
        public decimal? QtyOnReceipts { get; set; }
        public decimal? UnitCost { get; set; }
        public decimal? Amount { get; set; }
        public DateTime? Promised { get; set; }
    }
}
