using Suppliers.API.ApiResponses.Bill;
using Suppliers.API.ApiResponses.Check;
using Suppliers.API.ApiResponses.PurchaseOrder;

namespace Suppliers.API.Services
{
    public interface IPaymentSyncService
    {
        Task SyncPaymentAsync(List<CheckApi> billApis, string ownerUserId);
        Task RemoveOldPaymentGroupsAsync(string ownerUserId);
    }
}
