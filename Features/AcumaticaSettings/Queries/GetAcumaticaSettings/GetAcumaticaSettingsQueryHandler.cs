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

namespace Suppliers.API.Features.AcumaticaSettings.Queries.GetAcumaticaSetting
{
    public class GetAcumaticaSettingsQueryHandler : IRequestHandler<GetAcumaticaSettingsQuery, OperationResult<IEnumerable<GetAcumaticaSettingResponseDto>>>
    {
        private readonly IAcumaticaSettingRepository _acumaticaSettingRepository;

        public GetAcumaticaSettingsQueryHandler(IAcumaticaSettingRepository acumaticaSettingRepository)
        {
            _acumaticaSettingRepository = acumaticaSettingRepository;
        }

        public async Task<OperationResult<IEnumerable<GetAcumaticaSettingResponseDto>>> Handle(GetAcumaticaSettingsQuery request, CancellationToken cancellationToken)
        {
            var acsettings = await _acumaticaSettingRepository.GetAcumaticaSettingsAsync();

            var getAcumaticaSettingResponseDtos = acsettings.Select(acsetting => new GetAcumaticaSettingResponseDto
            {                
                AcumaticaBaseUrl = acsetting.AcumaticaBaseUrl ?? string.Empty,
                AcumaticaLoginName = acsetting.AcumaticaLoginName ?? string.Empty,
                AcumaticaLoginPassword = acsetting.AcumaticaLoginPassword ?? string.Empty,                
                AcumaticaLoginEndpoint = acsetting.AcumaticaLoginEndpoint ?? string.Empty,
                AcumaticaVendorEndpoint = acsetting.AcumaticaVendorEndpoint ?? string.Empty,
                AcumaticaPurchaseOrderEndpoint = acsetting.AcumaticaPurchaseOrderEndpoint ?? string.Empty,
                AcumaticaBillEndpoint = acsetting.AcumaticaBillEndpoint ?? string.Empty,
                AcumaticaCheckEndpoint = acsetting.AcumaticaCheckEndpoint ?? string.Empty,
                AcumaticaReceptionEndpoint = acsetting.AcumaticaReceptionEndpoint ?? string.Empty,

                SyncFrequencyMinutes = acsetting.SyncFrequencyMinutes,
                LastSyncDate = acsetting.LastSyncDate,
                LastSyncSuccessful = acsetting.LastSyncSuccessful,
                ExecuteSync = acsetting.ExecuteSync,
                IsSyncing = acsetting.IsSyncing,
                SyncResult = acsetting.SyncResult,
                SyncCount = acsetting.SyncCount,

                OwnerUserId = acsetting.OwnerUserId,
                OwnerUserName = acsetting.OwnerUser?.UserName ?? string.Empty,
                AcumaticaSettingId = acsetting.AcumaticaSettingId.ToString()
            });

            return OperationResult<IEnumerable<GetAcumaticaSettingResponseDto>>.SuccessResult(getAcumaticaSettingResponseDtos);
        }
    }
}
