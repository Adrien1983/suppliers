using MediatR;
using Suppliers.API.Common.Responses;
using Suppliers.API.Features.Owners.Dtos;
using Suppliers.API.Features.Suppliers.Dtos;

namespace Suppliers.API.Features.Owners.Queries.GetPaymentsStatisticByOwner
{
    public class GetPaymentsStatisticByOwnerQuery : IRequest<OperationResult<GetPaymentsStatisticByOwnerResponseDto>>
    {
        public string OwnerUserId { get; set; } = default!;
    }
}
