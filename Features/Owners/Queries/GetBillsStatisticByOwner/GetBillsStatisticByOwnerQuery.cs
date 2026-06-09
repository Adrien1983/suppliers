using MediatR;
using Suppliers.API.Common.Responses;
using Suppliers.API.Features.Owners.Dtos;
using Suppliers.API.Features.Suppliers.Dtos;

namespace Suppliers.API.Features.Owners.Queries.GetBillsStatisticByOwner
{
    public class GetBillsStatisticByOwnerQuery : IRequest<OperationResult<GetBillsStatisticByOwnerResponseDto>>
    {
        public string OwnerUserId { get; set; } = default!;
    }
}
