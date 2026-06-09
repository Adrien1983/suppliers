namespace Suppliers.API.Repositories.PurchaseOrderDetail
{
    public interface IPurchaseOrderDetailRepository : IRepository<Models.PurchaseOrderDetail>
    {
        // Add specific methods for PurchaseOrderDetail entity if needed
        Task<Models.PurchaseOrderDetail?> GetPurchaseOrderDetailByAcumaticaId(string acumaticaId, string ownerUserId);
        Task<IEnumerable<Models.PurchaseOrderDetail?>> GetPurchaseOrderDetailsByOwnerRemoveLogic(string ownerUserId);
    }
}
