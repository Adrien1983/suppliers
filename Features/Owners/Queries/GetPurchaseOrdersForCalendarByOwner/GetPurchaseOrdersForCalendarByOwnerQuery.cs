using MediatR;
using Suppliers.API.Common.Responses;
using Suppliers.API.Features.Owners.Dtos;
using Suppliers.API.Features.Suppliers.Dtos;

namespace Suppliers.API.Features.Owners.Queries.GetPurchaseOrdersForCalendarByOwner
{
    public class GetPurchaseOrdersForCalendarByOwnerQuery : IRequest<OperationResult<IEnumerable<GetPurchaseOrdersForCalendarByOwnerResponseDto>>>
    {
        public string OwnerUserId { get; set; } = default!;
    }
}
