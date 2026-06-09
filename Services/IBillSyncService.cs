using Suppliers.API.ApiResponses.Bill;
using Suppliers.API.ApiResponses.PurchaseOrder;

namespace Suppliers.API.Services
{
    public interface IBillSyncService
    {
        Task SyncBillAsync(List<BillApi> billApis, string ownerUserId);
        Task RemoveOldBillGroupsAsync(string ownerUserId);
    }
}
