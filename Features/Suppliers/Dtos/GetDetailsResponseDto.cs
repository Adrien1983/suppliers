namespace Suppliers.API.Features.Suppliers.Dtos
{
    public class GetDetailsResponseDto
    {

        public string? AcumaticaSupplierDataId { get; set; } = default!;
        public string? VendorID { get; set; } = default!;
        public string? VendorName { get; set; } = default!;
        public string? Email { get; set; } = default!;
        public string? Phone1 { get; set; } = default!;
        public string? Phone1Type { get; set; } = default!;
        public string? Phone2 { get; set; } = default!;
        public string? Phone2Type { get; set; } = default!;
        public string? CurrencyID { get; set; } = default!;
        public string? TaxRegistrationID { get; set; } = default!;
    }
}
