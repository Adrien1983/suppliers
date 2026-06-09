using MediatR;
using Suppliers.API.Common.Responses;
using Suppliers.API.Features.Owners.Dtos;
using Suppliers.API.Features.Suppliers.Dtos;

namespace Suppliers.API.Features.Owners.Queries.GetBillsByOwner
{
    public class GetBillsByOwnerQuery : IRequest<OperationResult<IEnumerable<GetBillsByOwnerResponseDto>>>
    {
        public string OwnerUserId { get; set; } = default!;
    }
}
