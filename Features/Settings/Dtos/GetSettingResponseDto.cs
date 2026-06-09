namespace Suppliers.API.Features.Settings.Dtos
{
    public class GetSettingResponseDto
    {
        public string? SatUuidValidationUrl { get; set; }
        public string SettingId { get; set; } = default!;  // ID of the setting      

    }
}
