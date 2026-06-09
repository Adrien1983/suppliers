using Microsoft.EntityFrameworkCore;
using Suppliers.API.Data;

namespace Suppliers.API.Repositories.BillDetail
{
    public class BillDetailRepository : Repository<Models.BillDetail>, IBillDetailRepository
    {
        private readonly ApplicationDbContext _context;
        public BillDetailRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }

        // Implement specific methods for BillDetail entity if needed  
        public async Task<Models.BillDetail?> GetBillDetailByAcumaticaId(string acumaticaId, string ownerUserId)
        {
            var existingBillDetail = await _context.BillDetails
                .FirstOrDefaultAsync(bd => bd.AcumaticaId == acumaticaId &&
                                           bd.Bill != null &&
                                           bd.Bill.SupplierUser != null &&
                                           bd.Bill.SupplierUser.OwnerUserId == ownerUserId);

            return existingBillDetail;
        }

        public async Task<IEnumerable<Models.BillDetail?>> GetBillDetailsByOwnerRemoveLogic(string ownerUserId)
        {
            var existingBillDetails = await _context.BillDetails
                .Where(bd => bd.Bill != null &&
                             bd.Bill.SupplierUser != null &&
                             bd.Bill.SupplierUser.OwnerUserId == ownerUserId).ToListAsync();

            return existingBillDetails;
        }
    }
}
