using MediatR;
using Suppliers.API.Common.Responses;
using Suppliers.API.Features.Suppliers.Dtos;

namespace Suppliers.API.Features.Suppliers.Queries.GetPurchaseOrderDetailsBySupplier
{
    public class GetPurchaseOrderDetailsBySupplierQuery : IRequest<OperationResult<IEnumerable<GetPurchaseOrderDetailsBySupplierResponseDto>>>
    {
        public string PurchaseOrderId { get; set; } = default!; // ID of the user associated with this license
    }
}
