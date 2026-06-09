using MediatR;
using Suppliers.API.Common.Responses;
using Suppliers.API.Features.Suppliers.Dtos;
using Suppliers.API.Features.Users.Dtos;

namespace Suppliers.API.Features.Users.Queries.GetSupplierProfile
{
    public class GetSupplierProfileQuery : IRequest<OperationResult<GetSupplierProfileResponseDto>>
    {
        public string SupplierId { get; set; } = default!;
    }
}
