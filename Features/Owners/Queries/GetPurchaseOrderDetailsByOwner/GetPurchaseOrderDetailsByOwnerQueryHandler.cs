using MediatR;
using Suppliers.API.Common.Responses;
using Suppliers.API.Features.Owners.Dtos;
using Suppliers.API.Features.Suppliers.Dtos;
using Suppliers.API.Repositories.PurchaseOrder;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Suppliers.API.Features.Owners.Queries.GetPurchaseOrderDetailsByOwner
{
    public class GetPurchaseOrderDetailsByOwnerQueryHandler : IRequestHandler<GetPurchaseOrderDetailsByOwnerQuery, OperationResult<IEnumerable<GetPurchaseOrderDetailsByOwnerResponseDto>>>
    {
        private readonly IPurchaseOrderRepository _purchaseOrderRepository;
        public GetPurchaseOrderDetailsByOwnerQueryHandler(IPurchaseOrderRepository purchaseOrderRepository)
        {
            _purchaseOrderRepository = purchaseOrderRepository;
        }

        public async Task<OperationResult<IEnumerable<GetPurchaseOrderDetailsByOwnerResponseDto>>> Handle(GetPurchaseOrderDetailsByOwnerQuery request, CancellationToken cancellationToken)
        {
            var purchaseOrderDetails = await _purchaseOrderRepository.GetPurchaseOrderDetails(Guid.Parse(request.PurchaseOrderId));

            var getPurchaseOrderDetailsByOwnerResponseDto = purchaseOrderDetails.Select(purchaseOrderDetail => new GetPurchaseOrderDetailsByOwnerResponseDto
            {
                PurchaseOrderDetailId = purchaseOrderDetail.PurchaseOrderDetailId.ToString(),
                Amount = purchaseOrderDetail.Amount,
                InventoryId = purchaseOrderDetail.InventoryId!,
                LineDescription = purchaseOrderDetail.LineDescription!,
                OrderedQty = purchaseOrderDetail.OrderedQty,
                Promised = purchaseOrderDetail.Promised,
                QtyOnReceipts = purchaseOrderDetail.QtyOnReceipts,
                UnitCost = purchaseOrderDetail.UnitCost,
                UOM = purchaseOrderDetail.UOM!
            });

            return OperationResult<IEnumerable<GetPurchaseOrderDetailsByOwnerResponseDto>>.SuccessResult(getPurchaseOrderDetailsByOwnerResponseDto);
        }
    }
}


