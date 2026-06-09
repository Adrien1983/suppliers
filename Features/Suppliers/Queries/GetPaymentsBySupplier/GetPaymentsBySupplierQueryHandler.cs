using MediatR;
using Suppliers.API.Common.Responses;
using Suppliers.API.Features.AcumaticaSync.Commands;
using Suppliers.API.Features.Licenses.Dtos;
using Suppliers.API.Features.Suppliers.Dtos;
using Suppliers.API.Models;
using Suppliers.API.Repositories.Bill;
using Suppliers.API.Repositories.Payment;
using System.ComponentModel;

namespace Suppliers.API.Features.Suppliers.Queries.GetPaymentsBySupplier
{
    public class GetPaymentsBySupplierQueryHandler : IRequestHandler<GetPaymentsBySupplierQuery, OperationResult<IEnumerable<GetPaymentsBySupplierResponseDto>>>
    {
        private readonly IPaymentRepository _paymentRepository;
        public GetPaymentsBySupplierQueryHandler(IPaymentRepository paymentRepository) 
        {
            _paymentRepository = paymentRepository;
        }

        public async Task<OperationResult<IEnumerable<GetPaymentsBySupplierResponseDto>>> Handle(GetPaymentsBySupplierQuery request, CancellationToken cancellationToken)
        {
            var payments = await _paymentRepository.GetPaymentsBySupplier(request.SupplierUserId);

            var getPaymentsBySupplierResponseDto = payments.Select(payment => new GetPaymentsBySupplierResponseDto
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

            return OperationResult<IEnumerable<GetPaymentsBySupplierResponseDto>>.SuccessResult(getPaymentsBySupplierResponseDto);
        }
    }
}
