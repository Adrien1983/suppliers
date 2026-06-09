using MediatR;
using Suppliers.API.Common.Responses;
using Suppliers.API.Features.Users.Dtos;

namespace Suppliers.API.Features.Users.Queries.GetOwners
{
    public class GetOwnersQuery : IRequest<OperationResult<IEnumerable<GetOwnerResponseDto>>>
    {
    }
}
