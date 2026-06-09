using MediatR;
using Suppliers.API.Common.Responses;
using Suppliers.API.Features.Suppliers.Dtos;

namespace Suppliers.API.Features.Suppliers.Queries.GetBillsBySupplier
{
    public class GetBillsBySupplierQuery : IRequest<OperationResult<IEnumerable<GetBillsBySupplierResponseDto>>>
    {
        public string SupplierUserId { get; set; } = default!;
    }
}
