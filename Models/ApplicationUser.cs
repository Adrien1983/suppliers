using Suppliers.API.Enums;
using Microsoft.AspNetCore.Identity;

namespace Suppliers.API.Models;

public class ApplicationUser : IdentityUser
{
    public string UserType { get; set; } = default!; // "Admin", "Owner", "Supplier"
    public string? CompanyName { get; set; } = default!;
    public string? Address { get; set;} = default!;
    public string? Rfc { get; set; }

    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}