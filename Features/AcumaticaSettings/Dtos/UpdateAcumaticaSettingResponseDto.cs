namespace Suppliers.API.Features.AcumaticaSettings.Dtos
{
    public class UpdateAcumaticaSettingResponseDto
    {
        public string AcumaticaBaseUrl { get; set; } = default!;
        public string AcumaticaLoginName { get; set; } = default!;
        public string AcumaticaLoginPassword { get; set; } = default!;
        public string AcumaticaLoginEndpoint { get; set; } = default!;
        public string AcumaticaVendorEndpoint { get; set; } = default!;
        public string AcumaticaPurchaseOrderEndpoint { get; set; } = default!;
        public string AcumaticaBillEndpoint { get; set; } = default!;
        public string AcumaticaCheckEndpoint { get; set; } = default!;
        public string AcumaticaReceptionEndpoint { get; set; } = default!;

        public int SyncFrequencyMinutes { get; set; }
        public DateTime? LastSyncDate { get; set; }
        public bool LastSyncSuccessful { get; set; }
        public bool ExecuteSync { get; set; }
        public bool IsSyncing { get; set; }
        public string? SyncResult { get; set; }
        public int SyncCount { get; set; }

        public string OwnerUserId { get; set; } = default!; // Owner user related with the ERPSetting
        public string OwnerUserName { get; set; } = default!; // User name of the Owner associated with this setting
        public string AcumaticaSettingId { get; set; } = default!;  // ID of the setting

    }
}
