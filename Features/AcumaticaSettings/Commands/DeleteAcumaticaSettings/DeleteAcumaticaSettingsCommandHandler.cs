using MediatR;
using Suppliers.API.Common.Responses;
using Suppliers.API.Data;
using Suppliers.API.Exceptions;
using Suppliers.API.Features.Licenses.Dtos;
using Suppliers.API.Features.Users.Dtos;
using Suppliers.API.Models;
using Suppliers.API.Repositories.AcumaticaSetting;
using Suppliers.API.Repositories.License;
using Suppliers.API.Repositories.User;
using System.Threading;
using System.Threading.Tasks;

namespace Suppliers.API.Features.AcumaticaSettings.Commands.DeleteAcumaticaSettings
{
    public class DeleteAcumaticaSettingsCommandHandler : IRequestHandler<DeleteAcumaticaSettingsCommand, OperationResult<bool>>
    {
        private readonly IUserRepository _userRepository;
        private readonly IAcumaticaSettingRepository _acumaticaSettingRepository;

        public DeleteAcumaticaSettingsCommandHandler(IUserRepository userRepository, IAcumaticaSettingRepository acumaticaSettingRepository)
        {
            _userRepository = userRepository;
            _acumaticaSettingRepository = acumaticaSettingRepository;
        }

        public async Task<OperationResult<bool>> Handle(DeleteAcumaticaSettingsCommand request, CancellationToken cancellationToken)
        {
            foreach (var ownerUserId in request.OwnerUserIds)
            {
                var acumaticaSetting = await _acumaticaSettingRepository.GetAcumaticaSettingByOwnerUserIdAsync(ownerUserId);
                if (acumaticaSetting != null)
                {
                    await _acumaticaSettingRepository.DeleteAsync(acumaticaSetting.AcumaticaSettingId);
                }
            }

            return OperationResult<bool>.SuccessResult(true);
        }
    }
}
