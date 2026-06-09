using MediatR;
using Suppliers.API.Common.Responses;
using Suppliers.API.Features.Owners.Dtos;
using Suppliers.API.Features.Suppliers.Dtos;

namespace Suppliers.API.Features.Owners.Queries.GetVendorsByOwner
{
    public class GetVendorsByOwnerQuery : IRequest<OperationResult<IEnumerable<GetVendorsByOwnerResponseDto>>>
    {
        public string OwnerUserId { get; set; } = default!;
    }
}
