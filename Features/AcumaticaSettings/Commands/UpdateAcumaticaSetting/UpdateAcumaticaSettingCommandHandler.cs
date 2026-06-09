using MediatR;
using Suppliers.API.Common.Responses;
using Suppliers.API.Data;
using Suppliers.API.Exceptions;
using Suppliers.API.Features.AcumaticaSettings.Dtos;
using Suppliers.API.Features.Licenses.Dtos;
using Suppliers.API.Features.Users.Dtos;
using Suppliers.API.Models;
using Suppliers.API.Repositories.AcumaticaSetting;
using Suppliers.API.Repositories.License;
using Suppliers.API.Repositories.User;
using System.Threading;
using System.Threading.Tasks;

namespace Suppliers.API.Features.AcumaticaSettings.Commands.UpdateAcumaticaSetting
{
    public class UpdateAcumaticaSettingCommandHandler : IRequestHandler<UpdateAcumaticaSettingCommand, OperationResult<UpdateAcumaticaSettingResponseDto>>
    {
        private readonly IUserRepository _userRepository;
        private readonly IAcumaticaSettingRepository _acumaticaSettingRepository;

        public UpdateAcumaticaSettingCommandHandler(IUserRepository userRepository, IAcumaticaSettingRepository acumaticaSettingRepository)
        {
            _userRepository = userRepository;
            _acumaticaSettingRepository = acumaticaSettingRepository;
        }

        public async Task<OperationResult<UpdateAcumaticaSettingResponseDto>> Handle(UpdateAcumaticaSettingCommand request, CancellationToken cancellationToken)
        {
            var userInDb = await _userRepository.GetByIdAsync(request.OwnerUserId);

            if (userInDb is null)
            {
                throw new NotFoundException("The User was not found.");
            }

            if (userInDb is OwnerUser ownerUser)
            {
                var acumaticaSetting = await _acumaticaSettingRepository.GetAcumaticaSettingByOwnerUserIdAsync(ownerUser.Id);
                if (acumaticaSetting == null)
                {
                    throw new NotFoundException("Acumatica setting not found.");
                }

                if(acumaticaSetting.IsSyncing)
                {
                    throw new AcumaticaSettingException("Please wait until the sync is complete before making changes.");
                }

                acumaticaSetting.UpdatedAt = DateTime.UtcNow;
                acumaticaSetting.AcumaticaBaseUrl = request.AcumaticaBaseUrl ?? acumaticaSetting.AcumaticaBaseUrl;
                acumaticaSetting.AcumaticaLoginEndpoint = request.AcumaticaLoginEndpoint ?? acumaticaSetting.AcumaticaLoginEndpoint;
                acumaticaSetting.AcumaticaLoginName = request.AcumaticaLoginName ?? acumaticaSetting.AcumaticaLoginName;
                acumaticaSetting.AcumaticaLoginPassword = request.AcumaticaLoginPassword ?? acumaticaSetting.AcumaticaLoginPassword;
                acumaticaSetting.AcumaticaVendorEndpoint = request.AcumaticaVendorEndpoint ?? acumaticaSetting.AcumaticaVendorEndpoint;
                acumaticaSetting.AcumaticaPurchaseOrderEndpoint = request.AcumaticaPurchaseOrderEndpoint ?? acumaticaSetting.AcumaticaPurchaseOrderEndpoint;
                acumaticaSetting.AcumaticaBillEndpoint = request.AcumaticaBillEndpoint ?? acumaticaSetting.AcumaticaBillEndpoint;
                acumaticaSetting.AcumaticaCheckEndpoint = request.AcumaticaCheckEndpoint ?? acumaticaSetting.AcumaticaCheckEndpoint;
                acumaticaSetting.AcumaticaReceptionEndpoint = request.AcumaticaReceptionEndpoint ?? acumaticaSetting.AcumaticaReceptionEndpoint;
                acumaticaSetting.SyncFrequencyMinutes = request.SyncFrequencyMinutes;
                acumaticaSetting.ExecuteSync = request.ExecuteSync;

                acumaticaSetting.IsSyncing = request.IsSyncing;
                acumaticaSetting.SyncCount = request.SyncCount;

                try
                {
                    await _acumaticaSettingRepository.UpdateAsync(acumaticaSetting);
                }
                catch (Exception ex)
                {
                    throw new DatabaseException(ex.Message);
                }

                var updateAcumaticaSettingResponseDto = new UpdateAcumaticaSettingResponseDto
                {
                    AcumaticaBaseUrl = acumaticaSetting.AcumaticaBaseUrl!,
                    AcumaticaLoginName = acumaticaSetting.AcumaticaLoginName!,
                    AcumaticaLoginPassword = acumaticaSetting.AcumaticaLoginPassword!,
                    AcumaticaLoginEndpoint = acumaticaSetting.AcumaticaLoginEndpoint!,
                    AcumaticaVendorEndpoint = acumaticaSetting.AcumaticaVendorEndpoint!,
                    AcumaticaPurchaseOrderEndpoint = acumaticaSetting.AcumaticaPurchaseOrderEndpoint!,
                    AcumaticaBillEndpoint = acumaticaSetting.AcumaticaBillEndpoint!,
                    AcumaticaCheckEndpoint = acumaticaSetting.AcumaticaCheckEndpoint!,
                    AcumaticaReceptionEndpoint = acumaticaSetting.AcumaticaReceptionEndpoint!,

                    SyncFrequencyMinutes = acumaticaSetting.SyncFrequencyMinutes,
                    LastSyncDate = acumaticaSetting.LastSyncDate,
                    LastSyncSuccessful = acumaticaSetting.LastSyncSuccessful,
                    ExecuteSync = acumaticaSetting.ExecuteSync,
                    IsSyncing = acumaticaSetting.IsSyncing,
                    SyncResult = acumaticaSetting.SyncResult,
                    SyncCount = acumaticaSetting.SyncCount,

                    OwnerUserId = acumaticaSetting.OwnerUserId,
                    OwnerUserName = acumaticaSetting.OwnerUser?.UserName ?? string.Empty,
                    AcumaticaSettingId = acumaticaSetting.AcumaticaSettingId.ToString(),
                };

                return OperationResult<UpdateAcumaticaSettingResponseDto>.SuccessResult(updateAcumaticaSettingResponseDto, "Acumatica setting created successfully.");
            }
            else
            {
                // The user is not of type OwnerUser
                throw new InvalidUserTypeException("The Acumatica setting must be associated with a user of type Owner.");
            }
        }
    }
}
