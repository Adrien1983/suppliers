using MediatR;
using Suppliers.API.Common.Responses;
using Suppliers.API.Data;
using Suppliers.API.Exceptions;
using Suppliers.API.Features.AcumaticaSettings.Dtos;
using Suppliers.API.Features.Licenses.Dtos;
using Suppliers.API.Features.Suppliers.Dtos;
using Suppliers.API.Features.Users.Dtos;
using Suppliers.API.Models;
using Suppliers.API.Repositories.AcumaticaSetting;
using Suppliers.API.Repositories.License;
using Suppliers.API.Repositories.Reception;
using Suppliers.API.Repositories.User;
using System.Runtime;
using System.Threading;
using System.Threading.Tasks;

namespace Suppliers.API.Features.Suppliers.Queries.GetXmlByReceptionBySupplier
{
    public class GetXmlByReceptionBySupplierQueryHandler : IRequestHandler<GetXmlByReceptionBySupplierQuery, OperationResult<GetXmlByReceptionBySupplierResponseDto>>
    {
        private readonly IReceptionRepository _receptionRepository;

        public GetXmlByReceptionBySupplierQueryHandler(IAcumaticaSettingRepository acumaticaSettingRepository, IReceptionRepository receptionRepository)
        {
            _receptionRepository = receptionRepository;
        }

        public async Task<OperationResult<GetXmlByReceptionBySupplierResponseDto>> Handle(GetXmlByReceptionBySupplierQuery request, CancellationToken cancellationToken)
        {
            //var receptions = await _receptionRepository.GetReceptionsBySupplier(request.SupplierUserId);

            var receptionIdGuid = Guid.Parse(request.ReceptionId);

            var reception = await _receptionRepository.GetByIdAsync(receptionIdGuid);

            var getXmlByReceptionResponseDto = new GetXmlByReceptionBySupplierResponseDto
            {
                ReceptionId = reception.ReceptionId.ToString(),
                XmlContent = reception.XmlContent ?? string.Empty,
                FileName = reception.FileName ?? string.Empty,
            };

            return OperationResult<GetXmlByReceptionBySupplierResponseDto>.SuccessResult(getXmlByReceptionResponseDto);
        }
    }
}
