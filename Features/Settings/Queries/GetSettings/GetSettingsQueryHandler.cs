using MediatR;
using Suppliers.API.Common.Responses;
using Suppliers.API.Data;
using Suppliers.API.Exceptions;
using Suppliers.API.Features.AcumaticaSettings.Dtos;
using Suppliers.API.Features.Licenses.Dtos;
using Suppliers.API.Features.Settings.Dtos;
using Suppliers.API.Features.Users.Dtos;
using Suppliers.API.Models;
using Suppliers.API.Repositories.AcumaticaSetting;
using Suppliers.API.Repositories.License;
using Suppliers.API.Repositories.Setting;
using Suppliers.API.Repositories.User;
using System.Threading;
using System.Threading.Tasks;

namespace Suppliers.API.Features.Settings.Queries.GetSettings
{
    public class GetSettingsQueryHandler : IRequestHandler<GetSettingsQuery, OperationResult<IEnumerable<GetSettingResponseDto>>>
    {
        private readonly ISettingRepository _settingRepository;

        public GetSettingsQueryHandler(ISettingRepository settingRepository)
        {
            _settingRepository = settingRepository;
        }

        public async Task<OperationResult<IEnumerable<GetSettingResponseDto>>> Handle(GetSettingsQuery request, CancellationToken cancellationToken)
        {
            var settings = await _settingRepository.GetSettingsAsync();

            var getSettingResponseDtos = settings.Select(setting => new GetSettingResponseDto
            {
                SatUuidValidationUrl = setting?.SatUuidValidationUrl ?? string.Empty, // Added null check for 'setting'
                SettingId = setting?.SettingId.ToString() ?? string.Empty // Added null check for 'setting'
            });

            return OperationResult<IEnumerable<GetSettingResponseDto>>.SuccessResult(getSettingResponseDtos);
        }
    }
}
