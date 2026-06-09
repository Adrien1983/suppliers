using Suppliers.API.Repositories.Payment.Dtos;

namespace Suppliers.API.Repositories.Payment
{
    public interface IPaymentRepository : IRepository<Models.Payment>
    {
        // Add specific methods for Payment entity if needed
        Task<Models.Payment?> GetPaymentByAcumaticaReferenceNumber(string acumaticaReferenceNumber, string supplierUserId, string ownerUserId);
        Task<IEnumerable<Models.Payment>> GetPaymentsBySupplier(string supplierUserId);
        Task<IEnumerable<Models.Payment>> GetPaymentsByOwner(string ownerUserId);
        Task<IEnumerable<Models.Payment>> GetPaymentsByOwnerRemoveLogic(string ownerUserId);
        Task<IEnumerable<Models.Payment>> GetPaymentsForStatisticsBySupplier(string supplierUserId);
        Task<IEnumerable<Models.Payment>> GetPaymentsForStatisticsByOwner(string ownerUserId);
        Task<IEnumerable<PaymentCalendarDto>> GetPaymentsForCalendarByOwner(string ownerUserId);
    }
}
