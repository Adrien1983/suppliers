using MediatR;
using Suppliers.API.Common.Responses;
using Suppliers.API.Features.AcumaticaSync.Commands;
using Suppliers.API.Features.Licenses.Dtos;
using Suppliers.API.Features.Owners.Dtos;
using Suppliers.API.Features.Suppliers.Dtos;
using Suppliers.API.Models;
using Suppliers.API.Repositories.Bill;
using Suppliers.API.Repositories.Payment;
using Suppliers.API.Repositories.PurchaseOrder;
using System.ComponentModel;

namespace Suppliers.API.Features.Owners.Queries.GetPurchaseOrdersForCalendarByOwner
{
    public class GetPurchaseOrdersForCalendarByOwnerQueryHandler : IRequestHandler<GetPurchaseOrdersForCalendarByOwnerQuery, OperationResult<IEnumerable<GetPurchaseOrdersForCalendarByOwnerResponseDto>>>
    {
        private readonly IPurchaseOrderRepository _purchaseOrderRepository;
        public GetPurchaseOrdersForCalendarByOwnerQueryHandler(IPurchaseOrderRepository purchaseOrderRepository) 
        {
            _purchaseOrderRepository = purchaseOrderRepository;
        }

        public async Task<OperationResult<IEnumerable<GetPurchaseOrdersForCalendarByOwnerResponseDto>>> Handle(GetPurchaseOrdersForCalendarByOwnerQuery request, CancellationToken cancellationToken)
        {
            var purchaseOrders = await _purchaseOrderRepository.GetPurchaseOrdersForCalendarByOwner(request.OwnerUserId);

            var getPurchaseOrdersForCalendarByOwnerResponseDto = purchaseOrders.Select(payment => new GetPurchaseOrdersForCalendarByOwnerResponseDto
            {
                Date = payment.Date,
                Status = payment.Status,
                Quantity = payment.Quantity,
            });

            return OperationResult<IEnumerable<GetPurchaseOrdersForCalendarByOwnerResponseDto>>.SuccessResult(getPurchaseOrdersForCalendarByOwnerResponseDto);

        }
    }
}
