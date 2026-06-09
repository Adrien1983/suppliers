using MediatR;
using Suppliers.API.Common.Responses;
using Suppliers.API.Features.Suppliers.Dtos;

namespace Suppliers.API.Features.Suppliers.Queries.GetBillsStatisticBySupplier
{
    public class GetBillsStatisticBySupplierQuery : IRequest<OperationResult<GetBillsStatisticBySupplierResponseDto>>
    {
        public string SupplierUserId { get; set; } = default!;
    }
}
