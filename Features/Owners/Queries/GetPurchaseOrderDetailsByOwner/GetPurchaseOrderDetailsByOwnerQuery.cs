using MediatR;
using Suppliers.API.Common.Responses;
using Suppliers.API.Features.Owners.Dtos;
using Suppliers.API.Features.Suppliers.Dtos;

namespace Suppliers.API.Features.Owners.Queries.GetPurchaseOrderDetailsByOwner
{
    public class GetPurchaseOrderDetailsByOwnerQuery : IRequest<OperationResult<IEnumerable<GetPurchaseOrderDetailsByOwnerResponseDto>>>
    {
        public string PurchaseOrderId { get; set; } = default!; // ID of the user associated with this license
    }
}
