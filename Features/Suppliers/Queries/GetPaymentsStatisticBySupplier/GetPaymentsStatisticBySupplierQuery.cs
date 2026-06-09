using MediatR;
using Suppliers.API.Common.Responses;
using Suppliers.API.Features.Suppliers.Dtos;

namespace Suppliers.API.Features.Suppliers.Queries.GetPaymentsStatisticBySupplier
{
    public class GetPaymentsStatisticBySupplierQuery : IRequest<OperationResult<GetPaymentsStatisticBySupplierResponseDto>>
    {
        public string SupplierUserId { get; set; } = default!;
    }
}
