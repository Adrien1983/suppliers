using MediatR;
using Suppliers.API.Common.Responses;
using Suppliers.API.Features.AcumaticaSync.Commands;
using Suppliers.API.Features.Licenses.Dtos;
using Suppliers.API.Features.Owners.Dtos;
using Suppliers.API.Features.Suppliers.Dtos;
using Suppliers.API.Models;
using Suppliers.API.Repositories.AcumaticaSupplierData;
using Suppliers.API.Repositories.Bill;
using Suppliers.API.Repositories.PurchaseOrder;
using System.ComponentModel;

namespace Suppliers.API.Features.Owners.Queries.GetVendorsByOwner
{
    public class GetVendorsByOwnerQueryHandler : IRequestHandler<GetVendorsByOwnerQuery, OperationResult<IEnumerable<GetVendorsByOwnerResponseDto>>>
    {
        private readonly IAcumaticaSupplierDataRepository _acumaticaSupplierDataRepository;
        public GetVendorsByOwnerQueryHandler(IAcumaticaSupplierDataRepository acumaticaSupplierDataRepository) 
        {
            _acumaticaSupplierDataRepository = acumaticaSupplierDataRepository;
        }

        public async Task<OperationResult<IEnumerable<GetVendorsByOwnerResponseDto>>> Handle(GetVendorsByOwnerQuery request, CancellationToken cancellationToken)
        {
            var vendors = await _acumaticaSupplierDataRepository.GetVendorsByOwner(request.OwnerUserId);

            var getVendorsByOwnerResponseDto = vendors.Select(vendor => new GetVendorsByOwnerResponseDto
            {
                AcumaticaSupplierDataId = vendor.AcumaticaSupplierDataId!,
                VendorID = vendor.VendorID!,
                VendorName = vendor.VendorName!,
                Email = vendor.Email!,
                Phone1 = vendor.Phone1!,
                Phone1Type = vendor.Phone1Type!,
                Phone2 = vendor.Phone2!,
                Phone2Type = vendor.Phone2Type!,
                CurrencyID = vendor.CurrencyID!,
                TaxRegistrationID = vendor.TaxRegistrationID!,
                HasPurchaseOrders = vendor.HasPurchaseOrders,
                HasBills = vendor.HasBills,
                HasPayments = vendor.HasPayments,
                HasReceptions = vendor.HasReceptions,
            });

            return OperationResult<IEnumerable<GetVendorsByOwnerResponseDto>>.SuccessResult(getVendorsByOwnerResponseDto);
        }
    }
}
