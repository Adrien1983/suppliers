using MediatR;
using Suppliers.API.Common.Responses;
using Suppliers.API.Features.AcumaticaSync.Commands;
using Suppliers.API.Features.Licenses.Dtos;
using Suppliers.API.Features.Owners.Dtos;
using Suppliers.API.Features.Suppliers.Dtos;
using Suppliers.API.Models;
using Suppliers.API.Repositories.PurchaseOrder;
using System.ComponentModel;

namespace Suppliers.API.Features.Owners.Queries.GetPurchaseOrdersStatisticByOwner
{
    public class GetPurchaseOrdersStatisticByOwnerQueryHandler : IRequestHandler<GetPurchaseOrdersStatisticByOwnerQuery, OperationResult<GetPurchaseOrdersStatisticByOwnerResponseDto>>
    {
        private readonly IPurchaseOrderRepository _purchaseOrderRepository;
        public GetPurchaseOrdersStatisticByOwnerQueryHandler(IPurchaseOrderRepository purchaseOrderRepository) 
        {
            _purchaseOrderRepository = purchaseOrderRepository;
        }

        public async Task<OperationResult<GetPurchaseOrdersStatisticByOwnerResponseDto>> Handle(GetPurchaseOrdersStatisticByOwnerQuery request, CancellationToken cancellationToken)
        {
            var purchaseOrders = await _purchaseOrderRepository.GetPurchaseOrdersForStatisticsByOwner(request.OwnerUserId);

            var closedPurchaseOrdersCount = purchaseOrders.Count(po => po.Status == "Closed");
            var openPurchaseOrdersCount = purchaseOrders.Count(po => po.Status == "Open");
            var completedPurchaseOrdersCount = purchaseOrders.Count(po => po.Status == "Completed");
            var canceledPurchaseOrdersCount = purchaseOrders.Count(po => po.Status == "Canceled");

            var getPurchaseOrdersStatisticByOwnerResponseDto = new GetPurchaseOrdersStatisticByOwnerResponseDto()
            {
                PurchaseOrdersCount = purchaseOrders.Count(),
                ClosedPurchaseOrdersCount = closedPurchaseOrdersCount,
                OpenPurchaseOrdersCount = openPurchaseOrdersCount,
                CompletedPurchaseOrdersCount = completedPurchaseOrdersCount,
                CanceledPurchaseOrdersCount = canceledPurchaseOrdersCount,
            };

            return OperationResult<GetPurchaseOrdersStatisticByOwnerResponseDto>.SuccessResult(getPurchaseOrdersStatisticByOwnerResponseDto);

        }
    }
}
