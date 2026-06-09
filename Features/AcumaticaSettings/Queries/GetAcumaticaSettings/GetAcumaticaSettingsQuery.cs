using MediatR;
using Suppliers.API.Common.Responses;
using Suppliers.API.Features.AcumaticaSettings.Dtos;
using Suppliers.API.Features.Licenses.Dtos;

namespace Suppliers.API.Features.AcumaticaSettings.Queries.GetAcumaticaSetting
{
    public class GetAcumaticaSettingsQuery : IRequest<OperationResult<IEnumerable<GetAcumaticaSettingResponseDto>>>
    {

    }
}
