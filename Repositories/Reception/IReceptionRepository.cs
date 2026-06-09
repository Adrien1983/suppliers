namespace Suppliers.API.Repositories.Reception
{
    public interface IReceptionRepository : IRepository<Models.Reception>
    {
        // Add specific methods for Reception entity if needed
        Task<Models.Reception?> GetReceptionByRowNumber(int rowNumber, string supplierUserId, string ownerUserId);
        Task<IEnumerable<Models.Reception>> GetReceptionsBySupplier(string supplierUserId);
        Task<IEnumerable<Models.Reception>> GetReceptionsByOwner(string ownerUserId);
        Task<IEnumerable<Models.Reception>> GetReceptionsByOwnerRemoveLogic(string ownerUserId);
    }
}
