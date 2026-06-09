namespace Suppliers.API.Features.Settings.Dtos
{
    public class CreateSettingResponseDto
    {
        public string? SatUuidValidationUrl { get; set; }
        public string SettingId { get; set; } = default!;  // ID of the setting
    }
}
