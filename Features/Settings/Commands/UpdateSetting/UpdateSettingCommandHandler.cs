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

namespace Suppliers.API.Features.Settings.Commands.UpdateSetting
{
    public class UpdateSettingCommandHandler : IRequestHandler<UpdateSettingCommand, OperationResult<UpdateSettingResponseDto>>
    {
        private readonly ISettingRepository _settingRepository;

        public UpdateSettingCommandHandler(ISettingRepository settingRepository)
        {
            _settingRepository = settingRepository;
        }

        public async Task<OperationResult<UpdateSettingResponseDto>> Handle(UpdateSettingCommand request, CancellationToken cancellationToken)
        {
            if (!Guid.TryParse(request.SettingId, out var settingIdGuid))
            {
                throw new ArgumentException("Invalid SettingId format.");
            }

            var setting = await _settingRepository.GetByIdAsync(settingIdGuid);

            if (setting == null)
            {
                throw new NotFoundException("Setting not found.");
            }

            setting.UpdatedAt = DateTime.UtcNow;
            setting.SatUuidValidationUrl = request.SatUuidValidationUrl ?? setting.SatUuidValidationUrl;

            try
            {
                await _settingRepository.UpdateAsync(setting);
            }
            catch (Exception ex)
            {
                throw new DatabaseException(ex.Message);
            }

            var updateSettingResponseDto = new UpdateSettingResponseDto
            {
                SatUuidValidationUrl = setting.SatUuidValidationUrl,
                SettingId = setting.SettingId.ToString(),
            };

            return OperationResult<UpdateSettingResponseDto>.SuccessResult(updateSettingResponseDto, "Setting updated successfully.");
        }
    }
}
