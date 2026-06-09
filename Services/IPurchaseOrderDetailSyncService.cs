using Suppliers.API.ApiResponses.PurchaseOrder;

namespace Suppliers.API.Services
{
    public interface IPurchaseOrderDetailSyncService
    {
        Task SyncPurchaseOrderDetailAsync(List<PurchaseOrderApi> purchaseOrderApis, string ownerUserId);
        Task RemoveOldPurchaseOrderDetailGroupsAsync(string ownerUserId);
    }
}
