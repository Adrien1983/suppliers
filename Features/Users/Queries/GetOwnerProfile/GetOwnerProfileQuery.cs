using MediatR;
using Suppliers.API.Common.Responses;
using Suppliers.API.Features.Suppliers.Dtos;
using Suppliers.API.Features.Users.Dtos;

namespace Suppliers.API.Features.Users.Queries.GetOwnerProfile
{
    public class GetOwnerProfileQuery : IRequest<OperationResult<GetOwnerProfileResponseDto>>
    {
        public string OwnerId { get; set; } = default!;
    }
}
