namespace Suppliers.API.Repositories.License
{
    public interface ILicenseRepository : IRepository<Models.License>
    {
        // Add specific methods for License entity if needed
        Task<Models.License?> GetLicenseByOwnerUserIdAsync(string ownerUserId);

        Task<IEnumerable<Models.License?>> GetLicensesAsync();
    }
}
