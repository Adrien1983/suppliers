using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using Suppliers.API.Enums;

namespace Suppliers.API.Models
{
    public class AcumaticaSyncLog
    {
        [Key]
        public Guid AcumaticaSyncLogId { get; set; }  // Primary key

        public string ActionDescription { get; set; } = default!;

        public DateTime CreatedAt { get; set; }

        // Foreign key to OwnerUser(AspNetUsers in data base)  
        [ForeignKey("OwnerUser")]
        public string OwnerUserId { get; set; } = default!; // Owner user related with the Acumatica Sync Log

        // Navigation property  
        public required OwnerUser OwnerUser { get; set; }

    }
}
