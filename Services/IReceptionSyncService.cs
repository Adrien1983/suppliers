using Suppliers.API.ApiResponses.Bill;
using Suppliers.API.ApiResponses.Check;
using Suppliers.API.ApiResponses.PurchaseOrder;
using Suppliers.API.ApiResponses.Reception;

namespace Suppliers.API.Services
{
    public interface IReceptionSyncService
    {
        Task SyncReceptionAsync(List<ReceptionResult> receptionApis, string ownerUserId);
        Task RemoveOldReceptionGroupsAsync(string ownerUserId);
    }
}
