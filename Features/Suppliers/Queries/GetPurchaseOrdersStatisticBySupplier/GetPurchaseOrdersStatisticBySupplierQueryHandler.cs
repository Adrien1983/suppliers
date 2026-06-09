using MediatR;
using Suppliers.API.Common.Responses;
using Suppliers.API.Features.AcumaticaSync.Commands;
using Suppliers.API.Features.Licenses.Dtos;
using Suppliers.API.Features.Suppliers.Dtos;
using Suppliers.API.Models;
using Suppliers.API.Repositories.PurchaseOrder;
using System.ComponentModel;

namespace Suppliers.API.Features.Suppliers.Queries.GetPurchaseOrdersStatisticBySupplier
{
    public class GetPurchaseOrdersStatisticBySupplierQueryHandler : IRequestHandler<GetPurchaseOrdersStatisticBySupplierQuery, OperationResult<GetPurchaseOrdersStatisticBySupplierResponseDto>>
    {
        private readonly IPurchaseOrderRepository _purchaseOrderRepository;
        public GetPurchaseOrdersStatisticBySupplierQueryHandler(IPurchaseOrderRepository purchaseOrderRepository) 
        {
            _purchaseOrderRepository = purchaseOrderRepository;
        }

        public async Task<OperationResult<GetPurchaseOrdersStatisticBySupplierResponseDto>> Handle(GetPurchaseOrdersStatisticBySupplierQuery request, CancellationToken cancellationToken)
        {
            var purchaseOrders = await _purchaseOrderRepository.GetPurchaseOrdersForStatisticsBySupplier(request.SupplierUserId);

            var closedPurchaseOrdersCount = purchaseOrders.Count(po => po.Status == "Closed");
            var openPurchaseOrdersCount = purchaseOrders.Count(po => po.Status == "Open");
            var completedPurchaseOrdersCount = purchaseOrders.Count(po => po.Status == "Completed");
            var canceledPurchaseOrdersCount = purchaseOrders.Count(po => po.Status == "Canceled");

            var getPurchaseOrdersStatisticBySupplierResponseDto = new GetPurchaseOrdersStatisticBySupplierResponseDto()
            {
                PurchaseOrdersCount = purchaseOrders.Count(),
                ClosedPurchaseOrdersCount = closedPurchaseOrdersCount,
                OpenPurchaseOrdersCount = openPurchaseOrdersCount,
                CompletedPurchaseOrdersCount = completedPurchaseOrdersCount,
                CanceledPurchaseOrdersCount = canceledPurchaseOrdersCount,
            };

            return OperationResult<GetPurchaseOrdersStatisticBySupplierResponseDto>.SuccessResult(getPurchaseOrdersStatisticBySupplierResponseDto);

        }
    }
}
