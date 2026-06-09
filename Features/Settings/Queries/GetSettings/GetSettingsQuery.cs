using MediatR;
using Suppliers.API.Common.Responses;
using Suppliers.API.Features.AcumaticaSettings.Dtos;
using Suppliers.API.Features.Licenses.Dtos;
using Suppliers.API.Features.Settings.Dtos;

namespace Suppliers.API.Features.Settings.Queries.GetSettings
{
    public class GetSettingsQuery : IRequest<OperationResult<IEnumerable<GetSettingResponseDto>>>
    {

    }
}
