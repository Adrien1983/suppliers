using Suppliers.API.Models;

namespace Suppliers.API.Services
{
    public interface ITokenService
    {
        string CreateToken(ApplicationUser user);
    }
}
