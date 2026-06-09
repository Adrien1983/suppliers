using MediatR;
using Suppliers.API.Common.Responses;
using Suppliers.API.Features.Owners.Dtos;
using Suppliers.API.Features.Suppliers.Dtos;

namespace Suppliers.API.Features.Owners.Queries.GetPaymentsForCalendarByOwner
{
    public class GetPaymentsForCalendarByOwnerQuery : IRequest<OperationResult<IEnumerable<GetPaymentsForCalendarByOwnerResponseDto>>>
    {
        public string OwnerUserId { get; set; } = default!;
    }
}
