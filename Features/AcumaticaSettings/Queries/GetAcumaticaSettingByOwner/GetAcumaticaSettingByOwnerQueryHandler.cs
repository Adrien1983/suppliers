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

namespace Suppliers.API.Features.AcumaticaSettings.Queries.GetAcumaticaSettingByOwner
{
    public class GetAcumaticaSettingByOwnerQueryHandler : IRequestHandler<GetAcumaticaSettingByOwnerQuery, OperationResult<GetAcumaticaSettingResponseDto>>
    {
        private readonly IUserRepository _userRepository;
        private readonly IAcumaticaSettingRepository _acumaticaSettingRepository;

        public GetAcumaticaSettingByOwnerQueryHandler(IUserRepository userRepository, IAcumaticaSettingRepository acumaticaSettingRepository)
        {
            _userRepository = userRepository;
            _acumaticaSettingRepository = acumaticaSettingRepository;
        }

        public async Task<OperationResult<GetAcumaticaSettingResponseDto>> Handle(GetAcumaticaSettingByOwnerQuery request, CancellationToken cancellationToken)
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

                var getAcumaticaSettingResponseDto = new GetAcumaticaSettingResponseDto
                {
                    AcumaticaBaseUrl = acumaticaSetting.AcumaticaBaseUrl ?? string.Empty,
                    AcumaticaLoginName = acumaticaSetting.AcumaticaLoginName ?? string.Empty,
                    AcumaticaLoginPassword = acumaticaSetting.AcumaticaLoginPassword ?? string.Empty,
                    AcumaticaLoginEndpoint = acumaticaSetting.AcumaticaLoginEndpoint ?? string.Empty,
                    AcumaticaVendorEndpoint = acumaticaSetting.AcumaticaVendorEndpoint ?? string.Empty,
                    AcumaticaPurchaseOrderEndpoint = acumaticaSetting.AcumaticaPurchaseOrderEndpoint ?? string.Empty,
                    AcumaticaBillEndpoint = acumaticaSetting.AcumaticaBillEndpoint ?? string.Empty,
                    AcumaticaCheckEndpoint = acumaticaSetting.AcumaticaCheckEndpoint ?? string.Empty,
                    AcumaticaReceptionEndpoint = acumaticaSetting.AcumaticaReceptionEndpoint ?? string.Empty,

                    SyncFrequencyMinutes = acumaticaSetting.SyncFrequencyMinutes,
                    LastSyncDate = acumaticaSetting.LastSyncDate,
                    LastSyncSuccessful = acumaticaSetting.LastSyncSuccessful,
                    ExecuteSync = acumaticaSetting.ExecuteSync,
                    SyncResult = acumaticaSetting.SyncResult,
                    SyncCount = acumaticaSetting.SyncCount,

                    OwnerUserId = acumaticaSetting.OwnerUserId,
                    OwnerUserName = acumaticaSetting.OwnerUser?.UserName ?? string.Empty,
                    AcumaticaSettingId = acumaticaSetting.AcumaticaSettingId.ToString()
                };

                return OperationResult<GetAcumaticaSettingResponseDto>.SuccessResult(getAcumaticaSettingResponseDto);
            }
            else
            {
                // The user is not of type OwnerUser
                throw new InvalidUserTypeException("The Acumatica setting must be associated with a user of type Owner.");
            }
        }
    }
}
