using Microsoft.EntityFrameworkCore;
using Suppliers.API.Data;
using Suppliers.API.Models;

namespace Suppliers.API.Repositories.Reception
{
    public class ReceptionRepository : Repository<Models.Reception>, IReceptionRepository
    {
        private readonly ApplicationDbContext _context;
        public ReceptionRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }

        // Implement specific methods for Reception entity if needed
        public async Task<Models.Reception?> GetReceptionByRowNumber(int rowNumber, string supplierUserId, string ownerUserId)
        {
            var existingReception = await _context.Receptions
                .Include(r => r.SupplierUser)
                .FirstOrDefaultAsync(r => r.RowNumber == rowNumber
                && r.SupplierUser != null
                && r.SupplierUserId == supplierUserId
                && r.SupplierUser.OwnerUserId == ownerUserId);

            return existingReception;
        }

        public async Task<IEnumerable<Models.Reception>> GetReceptionsBySupplier(string supplierUserId)
        {
            var receptions = await _context.Receptions
                .Where(r => r.SupplierUserId == supplierUserId).ToListAsync();

            return receptions;
        }

        public async Task<IEnumerable<Models.Reception>> GetReceptionsByOwner(string ownerUserId)
        {
            var receptions = await _context.Receptions
                .Where(r => r.SupplierUser != null && r.SupplierUser.OwnerUserId == ownerUserId)
                .ToListAsync();

            return receptions;
        }

        public async Task<IEnumerable<Models.Reception>> GetReceptionsByOwnerRemoveLogic(string ownerUserId)
        {
            var receptions = await _context.Receptions
                .Where(r => r.SupplierUser != null && r.SupplierUser.OwnerUserId == ownerUserId)
                .ToListAsync();

            return receptions;
        }
    }
}
