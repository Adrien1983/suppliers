using MediatR;
using Suppliers.API.Common.Responses;
using Suppliers.API.Features.Suppliers.Dtos;

namespace Suppliers.API.Features.Suppliers.Queries.GetBillDetailsBySupplier
{
    public class GetBillDetailsBySupplierQuery : IRequest<OperationResult<IEnumerable<GetBillDetailsBySupplierResponseDto>>>
    {
        public string BillId { get; set; } = default!;
    }
}
