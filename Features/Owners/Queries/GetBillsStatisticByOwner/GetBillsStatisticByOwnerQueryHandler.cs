using MediatR;
using Suppliers.API.Common.Responses;
using Suppliers.API.Features.AcumaticaSync.Commands;
using Suppliers.API.Features.Licenses.Dtos;
using Suppliers.API.Features.Owners.Dtos;
using Suppliers.API.Features.Suppliers.Dtos;
using Suppliers.API.Models;
using Suppliers.API.Repositories.Bill;
using Suppliers.API.Repositories.PurchaseOrder;
using System.ComponentModel;

namespace Suppliers.API.Features.Owners.Queries.GetBillsStatisticByOwner
{
    public class GetBillsStatisticByOwnerQueryHandler : IRequestHandler<GetBillsStatisticByOwnerQuery, OperationResult<GetBillsStatisticByOwnerResponseDto>>
    {
        private readonly IBillRepository _billRepository;
        public GetBillsStatisticByOwnerQueryHandler(IBillRepository billRepository) 
        {
            _billRepository = billRepository;
        }

        public async Task<OperationResult<GetBillsStatisticByOwnerResponseDto>> Handle(GetBillsStatisticByOwnerQuery request, CancellationToken cancellationToken)
        {
            var bills = await _billRepository.GetBillsForStatisticsByOwner(request.OwnerUserId);

            var closedBillsCount = bills.Count(po => po.Status == "Closed");
            var openBillsCount = bills.Count(po => po.Status == "Open");
            var onHoldBillsCount = bills.Count(po => po.Status == "On Hold");

            var getBillsStatisticByOwnerResponseDto = new GetBillsStatisticByOwnerResponseDto()
            {
                BillsCount = bills.Count(),
                ClosedBillsCount = closedBillsCount,
                OpenBillsCount = openBillsCount,
                OnholdBillsCount = onHoldBillsCount,
            };

            return OperationResult<GetBillsStatisticByOwnerResponseDto>.SuccessResult(getBillsStatisticByOwnerResponseDto);
        }
    }
}
