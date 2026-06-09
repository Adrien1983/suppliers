using MediatR;
using Suppliers.API.Common.Responses;
using Suppliers.API.Features.Suppliers.Dtos;
using Suppliers.API.Features.Users.Dtos;

namespace Suppliers.API.Features.Users.Queries.GetOwnerLicense
{
    public class GetOwnerLicenseQuery : IRequest<OperationResult<GetOwnerLicenseResponseDto>>
    {
        public string OwnerId { get; set; } = default!;
    }
}
