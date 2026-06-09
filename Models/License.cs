using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using Suppliers.API.Enums;

namespace Suppliers.API.Models
{
    public class License
    {
        [Key]
        public Guid LicenseId { get; set; }  // Primary key

        public required string Status { get; set; }

        public DateTime CreatedAt { get; set; }
        public DateTime ValidFrom { get; set; }
        public DateTime ValidUntil { get; set; }

        // Foreign key to OwnerUser(AspNetUsers in data base)  
        [ForeignKey("OwnerUser")]
        public string OwnerUserId { get; set; } = default!; // Owner user related with the license

        // Navigation property  
        public required OwnerUser OwnerUser { get; set; }

    }
}
