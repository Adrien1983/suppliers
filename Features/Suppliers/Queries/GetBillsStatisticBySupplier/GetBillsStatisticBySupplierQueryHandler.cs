using MediatR;
using Suppliers.API.Common.Responses;
using Suppliers.API.Features.AcumaticaSync.Commands;
using Suppliers.API.Features.Licenses.Dtos;
using Suppliers.API.Features.Suppliers.Dtos;
using Suppliers.API.Models;
using Suppliers.API.Repositories.Bill;
using Suppliers.API.Repositories.PurchaseOrder;
using System.ComponentModel;

namespace Suppliers.API.Features.Suppliers.Queries.GetBillsStatisticBySupplier
{
    public class GetBillsStatisticBySupplierQueryHandler : IRequestHandler<GetBillsStatisticBySupplierQuery, OperationResult<GetBillsStatisticBySupplierResponseDto>>
    {
        private readonly IBillRepository _billRepository;
        public GetBillsStatisticBySupplierQueryHandler(IBillRepository billRepository) 
        {
            _billRepository = billRepository;
        }

        public async Task<OperationResult<GetBillsStatisticBySupplierResponseDto>> Handle(GetBillsStatisticBySupplierQuery request, CancellationToken cancellationToken)
        {
            var bills = await _billRepository.GetBillsForStatisticsBySupplier(request.SupplierUserId);

            var closedBillsCount = bills.Count(po => po.Status == "Closed");
            var openBillsCount = bills.Count(po => po.Status == "Open");
            var onHoldBillsCount = bills.Count(po => po.Status == "On Hold");

            var getBillsStatisticBySupplierResponseDto = new GetBillsStatisticBySupplierResponseDto()
            {
                BillsCount = bills.Count(),
                ClosedBillsCount = closedBillsCount,
                OpenBillsCount = openBillsCount,
                OnholdBillsCount = onHoldBillsCount,
            };

            return OperationResult<GetBillsStatisticBySupplierResponseDto>.SuccessResult(getBillsStatisticBySupplierResponseDto);
        }
    }
}
