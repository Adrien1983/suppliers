using MediatR;
using Suppliers.API.Common.Responses;
using Suppliers.API.Features.Owners.Dtos;
using Suppliers.API.Features.Suppliers.Dtos;

namespace Suppliers.API.Features.Owners.Queries.GetBillsForCalendarByOwner
{
    public class GetBillsForCalendarByOwnerQuery : IRequest<OperationResult<IEnumerable<GetBillsForCalendarByOwnerResponseDto>>>
    {
        public string OwnerUserId { get; set; } = default!;
    }
}
