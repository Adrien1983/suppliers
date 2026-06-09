using MediatR;
using Suppliers.API.Common.Responses;
using Suppliers.API.Features.Suppliers.Dtos;
using Suppliers.API.Features.Users.Dtos;

namespace Suppliers.API.Features.Users.Queries.GetOwnerProfileBySupplier
{
    public class GetOwnerProfileBySupplierQuery : IRequest<OperationResult<GetOwnerProfileBySupplierResponseDto>>
    {
        public string SupplierId { get; set; } = default!;
    }
}
