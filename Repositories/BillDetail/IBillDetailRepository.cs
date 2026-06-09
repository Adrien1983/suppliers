namespace Suppliers.API.Repositories.BillDetail
{
    public interface IBillDetailRepository : IRepository<Models.BillDetail>
    {
        // Add specific methods for Bill Detail entity if needed
        Task<Models.BillDetail?> GetBillDetailByAcumaticaId(string acumaticaId, string ownerUserId);
        Task<IEnumerable<Models.BillDetail?>> GetBillDetailsByOwnerRemoveLogic(string ownerUserId);
    }
}
