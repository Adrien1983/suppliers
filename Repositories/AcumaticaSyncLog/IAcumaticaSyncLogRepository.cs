namespace Suppliers.API.Repositories.License
{
    public interface IAcumaticaSyncLogRepository : IRepository<Models.AcumaticaSyncLog>
    {
        // Add specific methods for License entity if needed
        Task<Models.AcumaticaSyncLog?> GetAcumaticaSyncLogByOwnerUserIdAndCreatedAtAsync(string ownerUserId, DateTime createdAt);

        Task<IEnumerable<Models.AcumaticaSyncLog>> GetAcumaticaSyncLogsGroupedByCreatedAtAsync(string ownerUserId);
    }


}
