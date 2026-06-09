using MediatR;
using Suppliers.API.Common.Responses;
using Suppliers.API.Features.Licenses.Dtos;

namespace Suppliers.API.Features.Licenses.Queries.GetLicenseByOwner
{
    public class GetLicenseByOwnerQuery : IRequest<OperationResult<GetLicenseResponseDto>>
    {
        public string OwnerUserId { get; set; } = default!; // ID of the user associated with this license
    }
}
