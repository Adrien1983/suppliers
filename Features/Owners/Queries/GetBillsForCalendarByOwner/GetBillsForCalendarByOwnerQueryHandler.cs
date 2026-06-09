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

namespace Suppliers.API.Features.Owners.Queries.GetBillsForCalendarByOwner
{
    public class GetBillsForCalendarByOwnerQueryHandler : IRequestHandler<GetBillsForCalendarByOwnerQuery, OperationResult<IEnumerable<GetBillsForCalendarByOwnerResponseDto>>>
    {
        private readonly IBillRepository _billRepository;
        public GetBillsForCalendarByOwnerQueryHandler(IBillRepository billRepository) 
        {
            _billRepository = billRepository;
        }

        public async Task<OperationResult<IEnumerable<GetBillsForCalendarByOwnerResponseDto>>> Handle(GetBillsForCalendarByOwnerQuery request, CancellationToken cancellationToken)
        {
            var bills = await _billRepository.GetBillsForCalendarByOwner(request.OwnerUserId);

            var getBillsForCalendarByOwnerResponseDto = bills.Select(payment => new GetBillsForCalendarByOwnerResponseDto
            {
                Date = payment.Date,
                Status = payment.Status,
                Quantity = payment.Quantity,
            });

            return OperationResult<IEnumerable<GetBillsForCalendarByOwnerResponseDto>>.SuccessResult(getBillsForCalendarByOwnerResponseDto);

        }
    }
}
