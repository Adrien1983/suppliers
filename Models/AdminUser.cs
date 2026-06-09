using Suppliers.API.Enums;

namespace Suppliers.API.Models
{
    public class AdminUser : ApplicationUser 
    { 
        public AdminUser() 
        {
            UserType = "Admin";
        } 
    }
}
