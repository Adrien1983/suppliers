using MediatR;
using Suppliers.API.Common.Responses;
using Suppliers.API.Data;
using Suppliers.API.Exceptions;
using Suppliers.API.Features.AcumaticaSettings.Dtos;
using Suppliers.API.Features.Licenses.Dtos;
using Suppliers.API.Features.Owners.Dtos;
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

namespace Suppliers.API.Features.Owners.Queries.GetXmlByReceptionByOwner
{
    public class GetXmlByReceptionByOwnerQueryHandler : IRequestHandler<GetXmlByReceptionByOwnerQuery, OperationResult<GetXmlByReceptionByOwnerResponseDto>>
    {
        private readonly IReceptionRepository _receptionRepository;

        public GetXmlByReceptionByOwnerQueryHandler(IReceptionRepository receptionRepository)
        {
            _receptionRepository = receptionRepository;
        }

        public async Task<OperationResult<GetXmlByReceptionByOwnerResponseDto>> Handle(GetXmlByReceptionByOwnerQuery request, CancellationToken cancellationToken)
        {
            var receptionIdGuid = Guid.Parse(request.ReceptionId);

            var reception = await _receptionRepository.GetByIdAsync(receptionIdGuid);

            var getXmlByReceptionByOwnerResponseDto = new GetXmlByReceptionByOwnerResponseDto
            {
                ReceptionId = reception.ReceptionId.ToString(),
                XmlContent = reception.XmlContent ?? string.Empty,
                FileName = reception.FileName ?? string.Empty,
            };

            return OperationResult<GetXmlByReceptionByOwnerResponseDto>.SuccessResult(getXmlByReceptionByOwnerResponseDto);
        }
    }
}
