using MediatR;
using Suppliers.API.Common.Responses;
using Suppliers.API.Features.Suppliers.Dtos;
using Suppliers.API.Features.Users.Dtos;

namespace Suppliers.API.Features.Users.Queries.GetAdminProfile
{
    public class GetAdminProfileQuery : IRequest<OperationResult<GetAdminProfileResponseDto>>
    {
        public string AdminId { get; set; } = default!;
    }
}
