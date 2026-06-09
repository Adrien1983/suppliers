namespace Suppliers.API.Repositories.AcumaticaSetting
{
    public interface IAcumaticaSettingRepository : IRepository<Models.AcumaticaSetting>
    {
        // Add specific methods for AcumaticaSetting entity if needed
        Task<Models.AcumaticaSetting?> GetAcumaticaSettingByOwnerUserIdAsync(string ownerUserId);

        Task<IEnumerable<Models.AcumaticaSetting?>> GetAcumaticaSettingsAsync();
    }
}
