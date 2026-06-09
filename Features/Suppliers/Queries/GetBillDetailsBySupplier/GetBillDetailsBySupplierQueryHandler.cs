using MediatR;
using Suppliers.API.Common.Responses;
using Suppliers.API.Features.Suppliers.Dtos;
using Suppliers.API.Repositories.Bill;
using Suppliers.API.Repositories.PurchaseOrder;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Suppliers.API.Features.Suppliers.Queries.GetBillDetailsBySupplier
{
    public class GetBillDetailsBySupplierQueryHandler : IRequestHandler<GetBillDetailsBySupplierQuery, OperationResult<IEnumerable<GetBillDetailsBySupplierResponseDto>>>
    {
        private readonly IPurchaseOrderRepository _purchaseOrderRepository;
        private readonly IBillRepository _billRepository;
        public GetBillDetailsBySupplierQueryHandler(IPurchaseOrderRepository purchaseOrderRepository, IBillRepository billRepository)
        {
            _purchaseOrderRepository = purchaseOrderRepository;
            _billRepository = billRepository;
        }

        public async Task<OperationResult<IEnumerable<GetBillDetailsBySupplierResponseDto>>> Handle(GetBillDetailsBySupplierQuery request, CancellationToken cancellationToken)
        {
            var billDetails = await _billRepository.GetBillDetails(Guid.Parse(request.BillId));

            var getBillDetailsResponseDto = billDetails.Select(billDetail => new GetBillDetailsBySupplierResponseDto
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
 
            return OperationResult<IEnumerable<GetBillDetailsBySupplierResponseDto>>.SuccessResult(getBillDetailsResponseDto);
        }
    }
}


