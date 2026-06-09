namespace Suppliers.API.Features.Suppliers.Dtos
{
    public class GetBillDetailsBySupplierResponseDto
    {
        public string BillDetailId { get; set; } = default!;
        public string POOrderNbr { get; set; } = default!;
        public string InventoryID { get; set; } = default!;
        public string Description { get; set; } = default!;
        public decimal? Qty { get; set; }
        public string UOM { get; set; } = default!;
        public decimal? UnitCost { get; set; }
        public decimal? Amount { get; set; }
        public string POReceiptNbr { get; set; } = default!;
    }
}
