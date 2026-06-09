using MediatR;
using Suppliers.API.Common.Responses;
using Suppliers.API.Features.Owners.Dtos;
using Suppliers.API.Features.Suppliers.Dtos;
using Suppliers.API.Repositories.Bill;
using Suppliers.API.Repositories.PurchaseOrder;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Suppliers.API.Features.Owners.Queries.GetBillDetailsByOwner
{
    public class GetBillDetailsByOwnerQueryHandler : IRequestHandler<GetBillDetailsByOwnerQuery, OperationResult<IEnumerable<GetBillDetailsByOwnerResponseDto>>>
    {
        private readonly IBillRepository _billRepository;
        public GetBillDetailsByOwnerQueryHandler(IBillRepository billRepository)
        {
            _billRepository = billRepository;
        }

        public async Task<OperationResult<IEnumerable<GetBillDetailsByOwnerResponseDto>>> Handle(GetBillDetailsByOwnerQuery request, CancellationToken cancellationToken)
        {
            var billDetails = await _billRepository.GetBillDetails(Guid.Parse(request.BillId));

            var getBillDetailsByOwnerResponseDto = billDetails.Select(billDetail => new GetBillDetailsByOwnerResponseDto
            {
                BillDetailId = billDetail.BillDetailId.ToString(),
                POOrderNbr = billDetail.POOrderNbr!,
                InventoryID = billDetail.InventoryID!,
                Description = billDetail.Description!,
                Qty = billDetail.Qty,
                UOM = billDetail.UOM!,
                UnitCost = billDetail.UnitCost,
                Amount = billDetail.Amount,                                               
                POReceiptNbr = billDetail.POReceiptNbr!,                                               
            });
 
            return OperationResult<IEnumerable<GetBillDetailsByOwnerResponseDto>>.SuccessResult(getBillDetailsByOwnerResponseDto);
        }
    }
}


