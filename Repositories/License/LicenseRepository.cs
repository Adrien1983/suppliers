using Microsoft.EntityFrameworkCore;
using Suppliers.API.Data;

namespace Suppliers.API.Repositories.License
{
    public class LicenseRepository : Repository<Models.License>, ILicenseRepository
    {
        private readonly ApplicationDbContext _context;
        public LicenseRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }

        // Implement specific methods for License entity if needed

        public async Task<Models.License?> GetLicenseByOwnerUserIdAsync(string ownerUserId)
        {
            return await _context.Licenses
                .Include(l => l.OwnerUser)
                .FirstOrDefaultAsync(l => l.OwnerUserId == ownerUserId);
        }

        public async Task<IEnumerable<Models.License?>> GetLicensesAsync()
        {
            return await _context.Licenses
                .Include(l => l.OwnerUser).ToListAsync();
        }

    }

}
