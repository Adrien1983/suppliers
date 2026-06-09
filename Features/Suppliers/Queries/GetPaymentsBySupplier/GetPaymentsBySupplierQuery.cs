using MediatR;
using Suppliers.API.Common.Responses;
using Suppliers.API.Features.Suppliers.Dtos;

namespace Suppliers.API.Features.Suppliers.Queries.GetPaymentsBySupplier
{
    public class GetPaymentsBySupplierQuery : IRequest<OperationResult<IEnumerable<GetPaymentsBySupplierResponseDto>>>
    {
        public string SupplierUserId { get; set; } = default!;
    }
}
