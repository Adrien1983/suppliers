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

namespace Suppliers.API.Features.Owners.Queries.GetPaymentsForCalendarByOwner
{
    public class GetPaymentsForCalendarByOwnerQueryHandler : IRequestHandler<GetPaymentsForCalendarByOwnerQuery, OperationResult<IEnumerable<GetPaymentsForCalendarByOwnerResponseDto>>>
    {
        private readonly IPaymentRepository _paymentRepository;
        public GetPaymentsForCalendarByOwnerQueryHandler(IPaymentRepository paymentRepository) 
        {
            _paymentRepository = paymentRepository;
        }

        public async Task<OperationResult<IEnumerable<GetPaymentsForCalendarByOwnerResponseDto>>> Handle(GetPaymentsForCalendarByOwnerQuery request, CancellationToken cancellationToken)
        {
            var payments = await _paymentRepository.GetPaymentsForCalendarByOwner(request.OwnerUserId);

            var getPaymentsForCalendarByOwnerResponseDto = payments.Select(payment => new GetPaymentsForCalendarByOwnerResponseDto
            {
                Date = payment.Date,
                Status = payment.Status,
                Quantity = payment.Quantity,
            });

            return OperationResult<IEnumerable<GetPaymentsForCalendarByOwnerResponseDto>>.SuccessResult(getPaymentsForCalendarByOwnerResponseDto);

        }
    }
}
