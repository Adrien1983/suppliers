using Suppliers.API.ApiResponses.Vendor;

namespace Suppliers.API.Services
{
    public interface ISupplierSyncService
    {
        Task SyncSuppliersAsync(List<VendorApi> vendorApis, string ownerUserId);
        Task RemoveOldSupplierAddressDataGroupsAsync(string ownerUserId);
        Task RemoveOldSupplierDataGroupsAsync(string ownerUserId);
    }
}
