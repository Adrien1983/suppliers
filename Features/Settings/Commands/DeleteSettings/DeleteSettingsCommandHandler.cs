using MediatR;
using Suppliers.API.Common.Responses;
using Suppliers.API.Repositories.Setting;

namespace Suppliers.API.Features.Settings.Commands.DeleteSettings
{
    public class DeleteSettingsCommandHandler : IRequestHandler<DeleteSettingsCommand, OperationResult<bool>>
    {
        private readonly ISettingRepository _settingRepository;

        public DeleteSettingsCommandHandler(ISettingRepository settingRepository)
        {
            _settingRepository = settingRepository;
        }

        public async Task<OperationResult<bool>> Handle(DeleteSettingsCommand request, CancellationToken cancellationToken)
        {
            foreach (var settingId in request.SettingIds)
            {
                if (!Guid.TryParse(settingId, out var settingIdGuid))
                {
                    throw new ArgumentException("Invalid SettingId format.");
                }
                await _settingRepository.DeleteAsync(settingIdGuid);
            }

            return OperationResult<bool>.SuccessResult(true);
        }
    }
}
