namespace Suppliers.API.Features.Owners.Dtos
{
    public class GetBillsStatisticByOwnerResponseDto
    {
        public int BillsCount { get; set; }
        public int ClosedBillsCount { get; set; }
        public int OpenBillsCount { get; set; }
        public int OnholdBillsCount { get; set; }
    }
}
