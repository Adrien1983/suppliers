using MediatR;
using Suppliers.API.Common.Responses;
using Suppliers.API.Features.AcumaticaSync.Commands;
using Suppliers.API.Features.Licenses.Dtos;
using Suppliers.API.Features.Suppliers.Dtos;
using Suppliers.API.Models;
using Suppliers.API.Repositories.PurchaseOrder;
using System.ComponentModel;

namespace Suppliers.API.Features.Suppliers.Queries.GetPurchaseOrdersBySupplier
{
    public class GetPurchaseOrdersBySupplierQueryHandler : IRequestHandler<GetPurchaseOrdersBySupplierQuery, OperationResult<IEnumerable<GetPurchaseOrdersBySupplierResponseDto>>>
    {
        private readonly IPurchaseOrderRepository _purchaseOrderRepository;
        public GetPurchaseOrdersBySupplierQueryHandler(IPurchaseOrderRepository purchaseOrderRepository) 
        {
            _purchaseOrderRepository = purchaseOrderRepository;
        }

        public async Task<OperationResult<IEnumerable<GetPurchaseOrdersBySupplierResponseDto>>> Handle(GetPurchaseOrdersBySupplierQuery request, CancellationToken cancellationToken)
        {
            // Call the optimized repository method
            var purchaseOrders = await _purchaseOrderRepository.GetPurchaseOrdersBySupplier(request.SupplierUserId);

            // Map the results to the response DTO
            var getPurchaseOrdersBySupplierResponseDto = purchaseOrders.Select(purchaseOrder => new GetPurchaseOrdersBySupplierResponseDto
            {
                PurchaseOrderId = purchaseOrder.PurchaseOrderId.ToString(),
                OrderNbr = purchaseOrder.OrderNbr!,
                VendorID = purchaseOrder.VendorID!,
                Type = purchaseOrder.Type!,
                Date = purchaseOrder.Date,
                PromisedOn = purchaseOrder.PromisedOn,
                CurrencyID = purchaseOrder.CurrencyID!,
                Status = purchaseOrder.Status!,
                OrderTotal = purchaseOrder.OrderTotal,
                HasDetails = purchaseOrder.HasDetails, // Use the boolean from the optimized query
                HasReceptions = purchaseOrder.HasReceptions // Use the boolean from the optimized query
            });

            return OperationResult<IEnumerable<GetPurchaseOrdersBySupplierResponseDto>>.SuccessResult(getPurchaseOrdersBySupplierResponseDto);
        }
    }
}
