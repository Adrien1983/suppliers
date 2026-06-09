namespace Suppliers.API.Features.Suppliers.Dtos
{
    public class GetBillsStatisticBySupplierResponseDto
    {
        public int BillsCount { get; set; }
        public int ClosedBillsCount { get; set; }
        public int OpenBillsCount { get; set; }
        public int OnholdBillsCount { get; set; }
    }
}
