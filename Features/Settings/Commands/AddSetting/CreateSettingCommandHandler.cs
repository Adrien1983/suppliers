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
using System.Runtime;
using System.Threading;
using System.Threading.Tasks;

namespace Suppliers.API.Features.Settings.Commands.AddSetting
{
    public class CreateSettingCommandHandler : IRequestHandler<CreateSettingCommand, OperationResult<CreateSettingResponseDto>>
    {
        private readonly ISettingRepository _settingRepository;

        public CreateSettingCommandHandler(ISettingRepository settingRepository)
        {
            _settingRepository = settingRepository;
        }

        public async Task<OperationResult<CreateSettingResponseDto>> Handle(CreateSettingCommand request, CancellationToken cancellationToken)
        {

            var setting = new Setting
            {
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                SatUuidValidationUrl = request.SatUuidValidationUrl,
            };

            try
            {
                await _settingRepository.AddAsync(setting);
            }
            catch (Exception ex)
            {
                throw new DatabaseException(ex.Message);
            }              

            var createSettingResponseDto = new CreateSettingResponseDto
            {
                SatUuidValidationUrl = setting.SatUuidValidationUrl,
                SettingId = setting.SettingId.ToString(),
            };

            return OperationResult<CreateSettingResponseDto>.SuccessResult(createSettingResponseDto, "Setting created successfully.");
            
        }
    }
}
