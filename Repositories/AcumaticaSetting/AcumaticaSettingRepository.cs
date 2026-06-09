using Microsoft.EntityFrameworkCore;
using Suppliers.API.Data;

namespace Suppliers.API.Repositories.AcumaticaSetting
{
    public class AcumaticaSettingRepository : Repository<Models.AcumaticaSetting>, IAcumaticaSettingRepository
    {
        private readonly ApplicationDbContext _context;
        public AcumaticaSettingRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }

        // Implement specific methods for AcumaticaSetting entity if needed

        public async Task<Models.AcumaticaSetting?> GetAcumaticaSettingByOwnerUserIdAsync(string ownerUserId) 
        { 
            return await _context.AcumaticaSettings.
                Include(acsett => acsett.OwnerUser).
                FirstOrDefaultAsync(acsett => acsett.OwnerUserId == ownerUserId); 
        }

        public async Task<IEnumerable<Models.AcumaticaSetting?>> GetAcumaticaSettingsAsync()
        {
            return await _context.AcumaticaSettings
                .Include(acsett => acsett.OwnerUser).ToListAsync();
        }

    }

}
