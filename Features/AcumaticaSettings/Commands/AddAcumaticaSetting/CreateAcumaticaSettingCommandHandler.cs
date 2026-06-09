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
using System.Runtime;
using System.Threading;
using System.Threading.Tasks;

namespace Suppliers.API.Features.AcumaticaSettings.Commands.AddAcumaticaSetting
{
    public class CreateAcumaticaSettingCommandHandler : IRequestHandler<CreateAcumaticaSettingCommand, OperationResult<CreateAcumaticaSettingResponseDto>>
    {
        private readonly IUserRepository _userRepository;
        private readonly IAcumaticaSettingRepository _acumaticaSettingRepository;

        public CreateAcumaticaSettingCommandHandler(IUserRepository userRepository, IAcumaticaSettingRepository acumaticaSettingRepository)
        {
            _userRepository = userRepository;
            _acumaticaSettingRepository = acumaticaSettingRepository;
        }

        public async Task<OperationResult<CreateAcumaticaSettingResponseDto>> Handle(CreateAcumaticaSettingCommand request, CancellationToken cancellationToken)
        {
            var userInDb = await _userRepository.GetOwnerUserAcumaticaSetting(request.OwnerUserId);

            if (userInDb is null)
            {
                throw new NotFoundException("The User was not found.");
            }

            if (userInDb is OwnerUser ownerUser)
            {
                // Check if an Acumatica setting already exists for this owner                
                if (ownerUser.AcumaticaSetting != null)
                {
                    throw new InvalidOperationException("An Acumatica setting already exists for this owner.");
                }

                var acumaticaSetting = new AcumaticaSetting
                {
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow,

                    AcumaticaBaseUrl = request.AcumaticaBaseUrl,
                    AcumaticaLoginEndpoint = request.AcumaticaLoginEndpoint,
                    AcumaticaLoginName = request.AcumaticaLoginName,
                    AcumaticaLoginPassword = request.AcumaticaLoginPassword,
                    AcumaticaVendorEndpoint = request.AcumaticaVendorEndpoint,
                    AcumaticaPurchaseOrderEndpoint = request.AcumaticaPurchaseOrderEndpoint,
                    AcumaticaBillEndpoint = request.AcumaticaBillEndpoint,
                    AcumaticaCheckEndpoint = request.AcumaticaCheckEndpoint,
                    AcumaticaReceptionEndpoint = request.AcumaticaReceptionEndpoint,

                    SyncFrequencyMinutes = request.SyncFrequencyMinutes,
                    ExecuteSync = request.ExecuteSync,

                    OwnerUser = ownerUser,
                };

                try
                {
                    await _acumaticaSettingRepository.AddAsync(acumaticaSetting);
                }
                catch (Exception ex)
                {
                    throw new DatabaseException(ex.Message);
                }              

                var createAcumaticaSettingResponseDto = new CreateAcumaticaSettingResponseDto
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
                    SyncResult = acumaticaSetting.SyncResult,
                    SyncCount = acumaticaSetting.SyncCount,
                    IsSyncing = acumaticaSetting.IsSyncing,

                    OwnerUserId = acumaticaSetting.OwnerUserId,
                    OwnerUserName = acumaticaSetting.OwnerUser?.UserName ?? string.Empty,
                    AcumaticaSettingId = acumaticaSetting.AcumaticaSettingId.ToString(),
                };

                return OperationResult<CreateAcumaticaSettingResponseDto>.SuccessResult(createAcumaticaSettingResponseDto, "Acumatica setting created successfully.");
            }
            else
            {
                // The user is not of type OwnerUser
                throw new InvalidUserTypeException("The Acumatica setting must be associated with a user of type Owner.");
            }
        }
    }
}
