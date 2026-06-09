using Suppliers.API.Repositories.AcumaticaSupplierData.Dtos;

namespace Suppliers.API.Repositories.AcumaticaSupplierData
{
    public interface IAcumaticaSupplierDataRepository : IRepository<Models.AcumaticaSupplierData>
    {
        // Add specific methods for AcumaticaSupplierData entity if needed
        Task<Models.AcumaticaSupplierData?> GetAcumaticaSupplierDataByVendorId(string vendorId, string ownerUserId);
        Task<Models.AcumaticaSupplierData?> GetAcumaticaSupplierDataBySupplierUserId(string supplierUserId);
        Task<IEnumerable<Models.AcumaticaSupplierData>> GetVendorsByOwnerRemoveLogic(string ownerUserId);
        Task<IEnumerable<AccSuppDataWithPOOrBillsOrPaymentsOrReceptionsByOwnerDto>> GetVendorsByOwner(string ownerUserId);
    }
}
