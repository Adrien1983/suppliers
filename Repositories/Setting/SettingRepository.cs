using Microsoft.EntityFrameworkCore;
using Suppliers.API.Data;

namespace Suppliers.API.Repositories.Setting
{
    public class SettingRepository : Repository<Models.Setting>, ISettingRepository
    {
        private readonly ApplicationDbContext _context;
        public SettingRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }

        // Implement specific methods for AcumaticaSetting entity if needed

        //public async Task<Models.AcumaticaSetting?> GetAcumaticaSettingByOwnerUserIdAsync(string ownerUserId) 
        //{ 
        //    return await _context.AcumaticaSettings.
        //        Include(acsett => acsett.OwnerUser).
        //        FirstOrDefaultAsync(acsett => acsett.OwnerUserId == ownerUserId); 
        //}

        public async Task<IEnumerable<Models.Setting?>> GetSettingsAsync()
        {
            return await _context.Settings.ToListAsync();
        }

    }

}
