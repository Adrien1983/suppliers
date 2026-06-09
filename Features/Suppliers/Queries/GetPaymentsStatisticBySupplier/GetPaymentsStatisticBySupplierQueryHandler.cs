using MediatR;
using Suppliers.API.Common.Responses;
using Suppliers.API.Features.AcumaticaSync.Commands;
using Suppliers.API.Features.Licenses.Dtos;
using Suppliers.API.Features.Suppliers.Dtos;
using Suppliers.API.Models;
using Suppliers.API.Repositories.Bill;
using Suppliers.API.Repositories.Payment;
using System.ComponentModel;

namespace Suppliers.API.Features.Suppliers.Queries.GetPaymentsStatisticBySupplier
{
    public class GetPaymentsStatisticBySupplierQueryHandler : IRequestHandler<GetPaymentsStatisticBySupplierQuery, OperationResult<GetPaymentsStatisticBySupplierResponseDto>>
    {
        private readonly IPaymentRepository _paymentRepository;
        public GetPaymentsStatisticBySupplierQueryHandler(IPaymentRepository paymentRepository) 
        {
            _paymentRepository = paymentRepository;
        }

        public async Task<OperationResult<GetPaymentsStatisticBySupplierResponseDto>> Handle(GetPaymentsStatisticBySupplierQuery request, CancellationToken cancellationToken)
        {
            var payments = await _paymentRepository.GetPaymentsForStatisticsBySupplier(request.SupplierUserId);

            var closedPaymentsCount = payments.Count(po => po.Status == "Closed");
            var openPaymentsCount = payments.Count(po => po.Status == "Open");

            var getPaymentsStatisticBySupplierResponseDto = new GetPaymentsStatisticBySupplierResponseDto()
            { 
                PaymentsCount = payments.Count(),
                ClosedPaymentsCount = closedPaymentsCount,
                OpenPaymentsCount = openPaymentsCount,
            };

            return OperationResult<GetPaymentsStatisticBySupplierResponseDto>.SuccessResult(getPaymentsStatisticBySupplierResponseDto);

        }
    }
}
