using Microsoft.EntityFrameworkCore;
using Suppliers.API.Data;

namespace Suppliers.API.Repositories.License
{
    public class AcumaticaSyncLogRepository : Repository<Models.AcumaticaSyncLog>, IAcumaticaSyncLogRepository
    {
        private readonly ApplicationDbContext _context;
        public AcumaticaSyncLogRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }

        // Implement specific methods for AcumaticaSyncLog entity if needed

        public async Task<Models.AcumaticaSyncLog?> GetAcumaticaSyncLogByOwnerUserIdAndCreatedAtAsync(string ownerUserId, DateTime createdAt)
        {
            return await _context.AcumaticaSyncLogs
                .Include(asl => asl.OwnerUser) // Include the OwnerUser navigation property
                .FirstOrDefaultAsync(asl => asl.OwnerUserId == ownerUserId && asl.CreatedAt == createdAt); // Filter by OwnerUserId and CreatedAt
        }

        public async Task<IEnumerable<Models.AcumaticaSyncLog>> GetAcumaticaSyncLogsGroupedByCreatedAtAsync(string ownerUserId)
        {
            return await _context.AcumaticaSyncLogs
                .Where(asl => asl.OwnerUserId == ownerUserId) // Filter by OwnerUserId
                .GroupBy(asl => asl.CreatedAt) // Group by CreatedAt
                .Select(group => group.First()) // Select the first record from each group
                .Include(asl => asl.OwnerUser) // Include OwnerUser navigation property
                .ToListAsync(); // Execute the query and return the results as a list
        }

    }

}
