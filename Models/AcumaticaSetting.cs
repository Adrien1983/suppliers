using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using Suppliers.API.Enums;

namespace Suppliers.API.Models
{
    public class AcumaticaSetting
    {
        [Key]
        public Guid AcumaticaSettingId { get; set; }  // Primary key

        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        // Endpoints for Acumatica
        public string? AcumaticaBaseUrl { get; set; }
        public string? AcumaticaLoginName { get; set; }
        public string? AcumaticaLoginPassword { get; set; }
        public string? AcumaticaLoginEndpoint { get; set; }
        public string? AcumaticaVendorEndpoint { get; set; }
        public string? AcumaticaPurchaseOrderEndpoint { get; set; }
        public string? AcumaticaBillEndpoint { get; set; }
        public string? AcumaticaCheckEndpoint { get; set; }
        public string? AcumaticaReceptionEndpoint { get; set; }

        // Sync fields
        public int SyncFrequencyMinutes { get; set; } = 60;  // Time between syncs (minutes)
        public DateTime? LastSyncDate { get; set; }  // Date of last sync
        public bool LastSyncSuccessful { get; set; } = false;  // Boolean indicating if the last sync was successful
        public bool ExecuteSync { get; set; } = false;  // Boolean to control if sync for that cloud should be executed
        public string? SyncResult { get; set; } // Result of the last sync
        public int SyncCount { get; set; } = 0;
        public bool IsSyncing { get; set; } = false;  // Boolean indicating if the sync is currently executing


        // Foreign key to OwnerUser(AspNetUsers in data base)  
        [ForeignKey("OwnerUser")]
        public string OwnerUserId { get; set; } = default!; // Owner user related with the AcumaticaSetting

        // Navigation property  
        public required OwnerUser OwnerUser { get; set; }

    }
}
