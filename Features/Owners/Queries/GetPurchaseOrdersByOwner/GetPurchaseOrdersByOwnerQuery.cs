using MediatR;
using Suppliers.API.Common.Responses;
using Suppliers.API.Features.Owners.Dtos;
using Suppliers.API.Features.Suppliers.Dtos;

namespace Suppliers.API.Features.Owners.Queries.GetPurchaseOrdersByOwner
{
    public class GetPurchaseOrdersByOwnerQuery : IRequest<OperationResult<IEnumerable<GetPurchaseOrdersByOwnerResponseDto>>>
    {
        public string OwnerUserId { get; set; } = default!; // ID of the owner
    }
}
