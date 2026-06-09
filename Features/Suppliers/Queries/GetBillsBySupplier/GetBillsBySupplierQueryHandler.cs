using MediatR;
using Suppliers.API.Common.Responses;
using Suppliers.API.Features.AcumaticaSync.Commands;
using Suppliers.API.Features.Licenses.Dtos;
using Suppliers.API.Features.Suppliers.Dtos;
using Suppliers.API.Models;
using Suppliers.API.Repositories.Bill;
using Suppliers.API.Repositories.PurchaseOrder;
using System.ComponentModel;

namespace Suppliers.API.Features.Suppliers.Queries.GetBillsBySupplier
{
    public class GetBillsBySupplierQueryHandler : IRequestHandler<GetBillsBySupplierQuery, OperationResult<IEnumerable<GetBillsBySupplierResponseDto>>>
    {
        private readonly IBillRepository _billRepository;
        public GetBillsBySupplierQueryHandler(IBillRepository billRepository) 
        {
            _billRepository = billRepository;
        }

        public async Task<OperationResult<IEnumerable<GetBillsBySupplierResponseDto>>> Handle(GetBillsBySupplierQuery request, CancellationToken cancellationToken)
        {
            var bills = await _billRepository.GetBillsBySupplier(request.SupplierUserId);

            var getBillsBySupplierResponseDto = bills.Select(bill => new GetBillsBySupplierResponseDto
            {
                BillId = bill.BillId.ToString(),
                ReferenceNbr = bill.ReferenceNbr!,
                Vendor = bill.Vendor!,
                Type = bill.Type!,
                Status = bill.Status!,
                Date = bill.Date,
                VendorRef = bill.VendorRef!,
                CurrencyID = bill.CurrencyID!,
                Terms = bill.Terms!,
                DueDate = bill.DueDate,                               
                Amount = bill.Amount,
                Balance = bill.Balance,
                HasDetails = bill.HasDetails,
                HasPayments = bill.HasPayments
            });            

            return OperationResult<IEnumerable<GetBillsBySupplierResponseDto>>.SuccessResult(getBillsBySupplierResponseDto);
        }
    }
}
