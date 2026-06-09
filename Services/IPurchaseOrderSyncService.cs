using Suppliers.API.ApiResponses.PurchaseOrder;

namespace Suppliers.API.Services
{
    public interface IPurchaseOrderSyncService
    {
        Task SyncPurchaseOrderAsync(List<PurchaseOrderApi> purchaseOrderApis, string ownerUserId);

        Task RemoveOldPurchaseOrderGroupsAsync(string ownerUserId);
    }
}
