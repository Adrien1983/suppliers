using MediatR;
using Suppliers.API.Common.Responses;
using Suppliers.API.Features.Suppliers.Dtos;

namespace Suppliers.API.Features.Suppliers.Queries.GetPurchaseOrdersStatisticBySupplier
{
    public class GetPurchaseOrdersStatisticBySupplierQuery : IRequest<OperationResult<GetPurchaseOrdersStatisticBySupplierResponseDto>>
    {
        public string SupplierUserId { get; set; } = default!; // ID of the user associated with this license
    }
}
