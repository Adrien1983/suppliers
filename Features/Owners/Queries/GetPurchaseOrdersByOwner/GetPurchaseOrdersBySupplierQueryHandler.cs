using MediatR;
using Suppliers.API.Common.Responses;
using Suppliers.API.Features.AcumaticaSync.Commands;
using Suppliers.API.Features.Licenses.Dtos;
using Suppliers.API.Features.Owners.Dtos;
using Suppliers.API.Features.Suppliers.Dtos;
using Suppliers.API.Models;
using Suppliers.API.Repositories.PurchaseOrder;
using System.ComponentModel;

namespace Suppliers.API.Features.Owners.Queries.GetPurchaseOrdersByOwner
{
    public class GetPurchaseOrdersByOwnerQueryHandler : IRequestHandler<GetPurchaseOrdersByOwnerQuery, OperationResult<IEnumerable<GetPurchaseOrdersByOwnerResponseDto>>>
    {
        private readonly IPurchaseOrderRepository _purchaseOrderRepository;
        public GetPurchaseOrdersByOwnerQueryHandler(IPurchaseOrderRepository purchaseOrderRepository) 
        {
            _purchaseOrderRepository = purchaseOrderRepository;
        }

        public async Task<OperationResult<IEnumerable<GetPurchaseOrdersByOwnerResponseDto>>> Handle(GetPurchaseOrdersByOwnerQuery request, CancellationToken cancellationToken)
        {
            // Call the optimized repository method
            var purchaseOrders = await _purchaseOrderRepository.GetPurchaseOrdersByOwner(request.OwnerUserId);

            // Map the results to the response DTO
            var getPurchaseOrdersByOwnerResponseDto = purchaseOrders.Select(purchaseOrder => new GetPurchaseOrdersByOwnerResponseDto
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

            return OperationResult<IEnumerable<GetPurchaseOrdersByOwnerResponseDto>>.SuccessResult(getPurchaseOrdersByOwnerResponseDto);
        }
    }
}
