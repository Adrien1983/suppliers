using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using Suppliers.API.Enums;

namespace Suppliers.API.Models
{
    public class Setting
    {
        [Key]
        public Guid SettingId { get; set; }  // Primary key

        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        // Global settings
        public string? SatUuidValidationUrl { get; set; }

    }
}
