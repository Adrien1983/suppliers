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

namespace Suppliers.API.Features.Owners.Queries.GetPaymentsByOwner
{
    public class GetPaymentsByOwnerQueryHandler : IRequestHandler<GetPaymentsByOwnerQuery, OperationResult<IEnumerable<GetPaymentsByOwnerResponseDto>>>
    {
        private readonly IPaymentRepository _paymentRepository;
        public GetPaymentsByOwnerQueryHandler(IPaymentRepository paymentRepository) 
        {
            _paymentRepository = paymentRepository;
        }

        public async Task<OperationResult<IEnumerable<GetPaymentsByOwnerResponseDto>>> Handle(GetPaymentsByOwnerQuery request, CancellationToken cancellationToken)
        {
            var payments = await _paymentRepository.GetPaymentsByOwner(request.OwnerUserId);

            var getPaymentsByOwnerResponseDto = payments.Select(payment => new GetPaymentsByOwnerResponseDto
            {
                PaymentId = payment.PaymentId.ToString(),
                ReferenceNbr = payment.ReferenceNbr!,
                Vendor = payment.Vendor!,
                Type = payment.Type!,
                Status = payment.Status!,
                ApplicationDate = payment.ApplicationDate,
                PaymentRef = payment.PaymentRef,
                PaymentMethod = payment.PaymentMethod,
                CurrencyID = payment.CurrencyID,
                Description = payment.Description,
                PaymentAmount = payment.PaymentAmount,
                BillId = payment.BillId.ToString()!
            });

            return OperationResult<IEnumerable<GetPaymentsByOwnerResponseDto>>.SuccessResult(getPaymentsByOwnerResponseDto);
        }
    }
}
