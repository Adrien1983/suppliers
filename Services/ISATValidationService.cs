using Suppliers.API.ApiResponses.Bill;
using Suppliers.API.ApiResponses.PurchaseOrder;
using Suppliers.API.Xmls.Cfdi;

namespace Suppliers.API.Services
{
    public interface ISatValidationService
    {
        Task<bool> ValidateSatAsync(string uuid, string endpoint);
    }


}
