namespace Suppliers.API.Repositories.AcumaticaSupplierAddressData
{
    public interface IAcumaticaSupplierAddressDataRepository : IRepository<Models.AcumaticaSupplierAddressData>
    {
        // Add specific methods for AcumaticaSupplierAddressData entity if needed
        Task<IEnumerable<Models.AcumaticaSupplierAddressData>> GetSupplierAddressDataByOwnerRemoveLogic(string ownerUserId);
    }
}
