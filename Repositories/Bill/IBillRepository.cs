using Suppliers.API.Repositories.Bill.Dtos;

namespace Suppliers.API.Repositories.Bill
{
    public interface IBillRepository : IRepository<Models.Bill>
    {
        // Add specific methods for Bill entity if needed
        Task<Models.Bill?> GetBillByAcumaticaReferenceNumber(string acumaticaReferenceNumber, string supplierUserId, string ownerUserId);
        //Task<IEnumerable<Models.Bill>> GetBillsBySupplier(string supplierUserId);
        Task<IEnumerable<BillWithDetailsOrPaymentsBySupplierDto>> GetBillsBySupplier(string supplierUserId);
        Task<IEnumerable<BillWithDetailsOrPaymentsByOwnerDto>> GetBillsByOwner(string ownerUserId);
        Task<IEnumerable<Models.Bill>> GetBillsForStatisticsBySupplier(string supplierUserId);
        Task<IEnumerable<Models.Bill>> GetBillsForStatisticsByOwner(string ownerUserId);
        Task<IEnumerable<Models.Bill>> GetBillsByOwnerRemoveLogic(string ownerUserId);
        Task<IEnumerable<Models.BillDetail>> GetBillDetails(Guid billId);
        Task<IEnumerable<BillCalendarDto>> GetBillsForCalendarByOwner(string ownerUserId);

    }
}
