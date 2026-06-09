using Suppliers.API.ApiResponses.Bill;
using Suppliers.API.ApiResponses.PurchaseOrder;

namespace Suppliers.API.Services
{
    public interface IBillDetailSyncService
    {
        Task SyncBillDetailAsync(List<BillApi> billApis, string ownerUserId);

        Task RemoveOldBillDetailGroupsAsync(string ownerUserId);
    }
}
