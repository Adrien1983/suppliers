using Suppliers.API.Models;

namespace Suppliers.API.Repositories.User
{

    public interface IUserRepository : IRepository<ApplicationUser>
    {
        // Add specific methods for User entity
        Task<ApplicationUser> RegisterUserAsync(ApplicationUser user, string password);
        Task<ApplicationUser> UpdateUserAsync(ApplicationUser user);
        Task DeleteUserAsync(string userId);
        Task<ApplicationUser> AuthenticateUserAsync(string email, string password);
        Task<ApplicationUser?> GetOwnerUserAcumaticaSetting(string ownerUserId);
        Task<ApplicationUser?> GetOwnerUserLicense(string ownerUserId);
        Task<ApplicationUser?> GetUserById(string userId);
        Task<ApplicationUser> GetSupplierUserById(string supplierUserId);
        Task<ApplicationUser?> GetOwnerUserById(string ownerUserId);
        Task<ApplicationUser?> GetAdminUserById(string adminId);
        Task<ApplicationUser?> GetAdmin();
        Task<OwnerUser?> GetOwnerBySupplierId(string supplierUserId);
        Task<OwnerUser?> GetOwnerLicenseBySupplierId(string supplierUserId);
        Task<OwnerUser?> GetOwnerLicenseByOwnerId(string ownerUserId);
        Task<IEnumerable<OwnerUser>> GetAllOwnerUsersAsync();
        Task<bool> EmailExistsAsync(string email);
    }
}
