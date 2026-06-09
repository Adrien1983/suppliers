using Microsoft.EntityFrameworkCore;
using Suppliers.API.Data;
using Suppliers.API.Models;

namespace Suppliers.API.Repositories.PurchaseOrderDetail
{
    public class PurchaseOrderDetailRepository : Repository<Models.PurchaseOrderDetail>, IPurchaseOrderDetailRepository
    {
        private readonly ApplicationDbContext _context;
        public PurchaseOrderDetailRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }

        // Implement specific methods for PurchaseOrderDetail entity if needed

        public async Task<Models.PurchaseOrderDetail?> GetPurchaseOrderDetailByAcumaticaId(string acumaticaId, string ownerUserId)
        {
            var existingPurchaseOrderDetail = await _context.PurchaseOrderDetails
                .FirstOrDefaultAsync(pod => pod.AcumaticaId == acumaticaId &&
                                             pod.PurchaseOrder != null &&
                                             pod.PurchaseOrder.SupplierUser != null &&
                                             pod.PurchaseOrder.SupplierUser.OwnerUserId == ownerUserId);

            return existingPurchaseOrderDetail;
        }

        public async Task<IEnumerable<Models.PurchaseOrderDetail?>> GetPurchaseOrderDetailsByOwnerRemoveLogic(string ownerUserId)
        {
            var existingPurchaseOrdersDetails = await _context.PurchaseOrderDetails
                .Where(pod => pod.PurchaseOrder != null &&
                              pod.PurchaseOrder.SupplierUser != null &&
                              pod.PurchaseOrder.SupplierUser.OwnerUserId == ownerUserId).ToListAsync();

            return existingPurchaseOrdersDetails;
        }
    }
}
