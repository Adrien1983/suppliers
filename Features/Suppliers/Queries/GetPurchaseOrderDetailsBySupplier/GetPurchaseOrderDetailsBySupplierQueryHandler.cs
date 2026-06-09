using MediatR;
using Suppliers.API.Common.Responses;
using Suppliers.API.Features.Suppliers.Dtos;
using Suppliers.API.Repositories.PurchaseOrder;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Suppliers.API.Features.Suppliers.Queries.GetPurchaseOrderDetailsBySupplier
{
    public class GetPurchaseOrderDetailsBySupplierQueryHandler : IRequestHandler<GetPurchaseOrderDetailsBySupplierQuery, OperationResult<IEnumerable<GetPurchaseOrderDetailsBySupplierResponseDto>>>
    {
        private readonly IPurchaseOrderRepository _purchaseOrderRepository;
        public GetPurchaseOrderDetailsBySupplierQueryHandler(IPurchaseOrderRepository purchaseOrderRepository)
        {
            _purchaseOrderRepository = purchaseOrderRepository;
        }

        public async Task<OperationResult<IEnumerable<GetPurchaseOrderDetailsBySupplierResponseDto>>> Handle(GetPurchaseOrderDetailsBySupplierQuery request, CancellationToken cancellationToken)
        {
            var purchaseOrderDetails = await _purchaseOrderRepository.GetPurchaseOrderDetails(Guid.Parse(request.PurchaseOrderId));

            var getPurchaseOrderDetailsResponseDto = purchaseOrderDetails.Select(purchaseOrderDetail => new GetPurchaseOrderDetailsBySupplierResponseDto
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

            return OperationResult<IEnumerable<GetPurchaseOrderDetailsBySupplierResponseDto>>.SuccessResult(getPurchaseOrderDetailsResponseDto);
        }
    }
}


