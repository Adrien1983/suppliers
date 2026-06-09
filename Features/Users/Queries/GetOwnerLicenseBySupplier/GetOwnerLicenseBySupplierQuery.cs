using MediatR;
using Suppliers.API.Common.Responses;
using Suppliers.API.Features.Suppliers.Dtos;
using Suppliers.API.Features.Users.Dtos;

namespace Suppliers.API.Features.Users.Queries.GetOwnerLicenseBySupplier
{
    public class GetOwnerLicenseBySupplierQuery : IRequest<OperationResult<GetOwnerLicenseResponseDto>>
    {
        public string SupplierId { get; set; } = default!;
    }
}
