namespace Suppliers.API.Features.Owners.Dtos
{
    public class GetPaymentsForCalendarByOwnerResponseDto
    {
        //public int PaymentsCount { get; set; }
        //public int ClosedPaymentsCount { get; set; }
        //public int OpenPaymentsCount { get; set; }

        public DateTime? Date { get; set; }
        public string Status { get; set; }
        public int Quantity { get; set; }
    }
}
