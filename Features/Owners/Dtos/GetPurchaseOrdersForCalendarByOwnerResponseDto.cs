namespace Suppliers.API.Features.Owners.Dtos
{
    public class GetPurchaseOrdersForCalendarByOwnerResponseDto
    {
        public DateTime? Date { get; set; }
        public string Status { get; set; }
        public int Quantity { get; set; }
    }
}
