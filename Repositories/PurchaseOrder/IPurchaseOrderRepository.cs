using Suppliers.API.Repositories.PurchaseOrder.Dtos;

namespace Suppliers.API.Repositories.PurchaseOrder
{
    public interface IPurchaseOrderRepository : IRepository<Models.PurchaseOrder>
    {
        // Add specific methods for PurchaseOrder entity if needed
        Task<Models.PurchaseOrder?> GetPurchaseOrderByOrderNumber(string orderNumber, string supplierUserId, string ownerUserId);

        //Task<IEnumerable<Models.PurchaseOrder>> GetPurchaseOrdersBySupplier(string supplierUserId);
        Task<IEnumerable<PurchaseOrderWithDetailsOrReceptionsBySupplierDto>> GetPurchaseOrdersBySupplier(string supplierUserId);
        Task<IEnumerable<PurchaseOrderWithDetailsOrReceptionsByOwnerDto>> GetPurchaseOrdersByOwner(string ownerUserId);
        
        Task<IEnumerable<Models.PurchaseOrder>> GetPurchaseOrdersForStatisticsBySupplier(string supplierUserId);
        Task<IEnumerable<Models.PurchaseOrder>> GetPurchaseOrdersForStatisticsByOwner(string ownerUserId);
        Task<IEnumerable<Models.PurchaseOrder>> GetPurchaseOrdersByOwnerRemoveLogic(string ownerUserId);
        Task<IEnumerable<Models.PurchaseOrderDetail>> GetPurchaseOrderDetails(Guid purchaseOrderId);
        
        Task<IEnumerable<PurchaseOrderCalendarDto>> GetPurchaseOrdersForCalendarByOwner(string ownerUserId);
    }
}
