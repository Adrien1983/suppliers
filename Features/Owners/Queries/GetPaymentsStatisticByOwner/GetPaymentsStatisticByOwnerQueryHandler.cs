using MediatR;
using Suppliers.API.Common.Responses;
using Suppliers.API.Features.AcumaticaSync.Commands;
using Suppliers.API.Features.Licenses.Dtos;
using Suppliers.API.Features.Owners.Dtos;
using Suppliers.API.Features.Suppliers.Dtos;
using Suppliers.API.Models;
using Suppliers.API.Repositories.Bill;
using Suppliers.API.Repositories.Payment;
using System.ComponentModel;

namespace Suppliers.API.Features.Owners.Queries.GetPaymentsStatisticByOwner
{
    public class GetPaymentsStatisticByOwnerQueryHandler : IRequestHandler<GetPaymentsStatisticByOwnerQuery, OperationResult<GetPaymentsStatisticByOwnerResponseDto>>
    {
        private readonly IPaymentRepository _paymentRepository;
        public GetPaymentsStatisticByOwnerQueryHandler(IPaymentRepository paymentRepository) 
        {
            _paymentRepository = paymentRepository;
        }

        public async Task<OperationResult<GetPaymentsStatisticByOwnerResponseDto>> Handle(GetPaymentsStatisticByOwnerQuery request, CancellationToken cancellationToken)
        {
            var payments = await _paymentRepository.GetPaymentsForStatisticsByOwner(request.OwnerUserId);

            var closedPaymentsCount = payments.Count(po => po.Status == "Closed");
            var openPaymentsCount = payments.Count(po => po.Status == "Open");

            var getPaymentsStatisticByOwnerResponseDto = new GetPaymentsStatisticByOwnerResponseDto()
            { 
                PaymentsCount = payments.Count(),
                ClosedPaymentsCount = closedPaymentsCount,
                OpenPaymentsCount = openPaymentsCount,
            };

            return OperationResult<GetPaymentsStatisticByOwnerResponseDto>.SuccessResult(getPaymentsStatisticByOwnerResponseDto);

        }
    }
}
