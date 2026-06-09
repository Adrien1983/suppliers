namespace Suppliers.API.Repositories.Setting
{
    public interface ISettingRepository : IRepository<Models.Setting>
    {
        Task<IEnumerable<Models.Setting?>> GetSettingsAsync();
    }
}
