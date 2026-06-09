using MediatR;
using Suppliers.API.Common.Responses;
using Suppliers.API.Features.AcumaticaSync.Commands;
using Suppliers.API.Features.Licenses.Dtos;
using Suppliers.API.Features.Suppliers.Dtos;
using Suppliers.API.Models;
using Suppliers.API.Repositories.AcumaticaSupplierData;
using Suppliers.API.Repositories.Bill;
using Suppliers.API.Repositories.PurchaseOrder;
using System.ComponentModel;

namespace Suppliers.API.Features.Suppliers.Queries.GetDetails
{
    public class GetDetailsQueryHandler : IRequestHandler<GetDetailsQuery, OperationResult<GetDetailsResponseDto>>
    {
        private readonly IAcumaticaSupplierDataRepository _acumaticaSupplierDataRepository;
        public GetDetailsQueryHandler(IAcumaticaSupplierDataRepository acumaticaSupplierDataRepository) 
        {
            _acumaticaSupplierDataRepository = acumaticaSupplierDataRepository;
        }

        public async Task<OperationResult<GetDetailsResponseDto>> Handle(GetDetailsQuery request, CancellationToken cancellationToken)
        {
            var detail = await _acumaticaSupplierDataRepository.GetAcumaticaSupplierDataBySupplierUserId(request.SupplierUserId);

            var getDetailsResponseDto = new GetDetailsResponseDto
            {
                AcumaticaSupplierDataId = detail!.AcumaticaSupplierDataId.ToString(),
                VendorID = detail.VendorID!,
                VendorName = detail.VendorName!,
                Email = detail.Email!,
                Phone1 = detail.Phone1!,
                Phone1Type = detail.Phone1Type!,
                Phone2 = detail.Phone2!,
                Phone2Type = detail.Phone2Type!,
                CurrencyID = detail.CurrencyID!,                             
                TaxRegistrationID = detail.TaxRegistrationID!,                           
            };

            return OperationResult<GetDetailsResponseDto>.SuccessResult(getDetailsResponseDto);
        }
    }
}
