namespace Suppliers.API.Features.Owners.Dtos
{
    public class GetPaymentsStatisticByOwnerResponseDto
    {
        public int PaymentsCount { get; set; }
        public int ClosedPaymentsCount { get; set; }
        public int OpenPaymentsCount { get; set; }
    }
}
