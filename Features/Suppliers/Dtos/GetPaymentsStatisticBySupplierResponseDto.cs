namespace Suppliers.API.Features.Suppliers.Dtos
{
    public class GetPaymentsStatisticBySupplierResponseDto
    {
        public int PaymentsCount { get; set; }
        public int ClosedPaymentsCount { get; set; }
        public int OpenPaymentsCount { get; set; }
    }
}
