namespace Suppliers.API.Repositories.Payment.Dtos
{
    public class PaymentCalendarDto
    {
        public DateTime? Date { get; set; }
        public string Status { get; set; }
        public int Quantity { get; set; }

    }
}
