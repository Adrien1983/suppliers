using MediatR;
using Suppliers.API.Common.Responses;
using Suppliers.API.Features.Suppliers.Dtos;

namespace Suppliers.API.Features.Suppliers.Queries.GetPurchaseOrdersBySupplier
{
    public class GetPurchaseOrdersBySupplierQuery : IRequest<OperationResult<IEnumerable<GetPurchaseOrdersBySupplierResponseDto>>>
    {
        public string SupplierUserId { get; set; } = default!; // ID of the user associated with this license
    }
}
