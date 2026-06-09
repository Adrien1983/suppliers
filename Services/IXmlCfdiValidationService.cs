using Suppliers.API.ApiResponses.Bill;
using Suppliers.API.ApiResponses.PurchaseOrder;
using Suppliers.API.Models;
using Suppliers.API.Xmls.Cfdi;

namespace Suppliers.API.Services
{
    public interface ICfdiValidationService
    {
        bool Validate(CfdiComprobante cfdiComprobante, Reception reception, string rfc);
    }
}
