using MediatR;
using Suppliers.API.Common.Responses;
using Suppliers.API.Features.Owners.Dtos;
using Suppliers.API.Features.Suppliers.Dtos;

namespace Suppliers.API.Features.Owners.Queries.GetPaymentsByOwner
{
    public class GetPaymentsByOwnerQuery : IRequest<OperationResult<IEnumerable<GetPaymentsByOwnerResponseDto>>>
    {
        public string OwnerUserId { get; set; } = default!;
    }
}
