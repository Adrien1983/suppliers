using MediatR;
using Suppliers.API.Common.Responses;
using Suppliers.API.Features.Owners.Dtos;
using Suppliers.API.Features.Suppliers.Dtos;

namespace Suppliers.API.Features.Owners.Queries.GetBillDetailsByOwner
{
    public class GetBillDetailsByOwnerQuery : IRequest<OperationResult<IEnumerable<GetBillDetailsByOwnerResponseDto>>>
    {
        public string BillId { get; set; } = default!;
    }
}
