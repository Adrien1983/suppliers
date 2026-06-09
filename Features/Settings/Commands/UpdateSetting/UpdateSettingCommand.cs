using MediatR;
using Suppliers.API.Common.Responses;
using Suppliers.API.Features.AcumaticaSettings.Dtos;
using Suppliers.API.Features.Settings.Dtos;
using System.ComponentModel.DataAnnotations.Schema;

namespace Suppliers.API.Features.Settings.Commands.UpdateSetting
{
    public class UpdateSettingCommand : IRequest<OperationResult<UpdateSettingResponseDto>>
    {
        public string? SatUuidValidationUrl { get; set; }
        public string? SettingId { get; set; }

        // Endpoints for Acumatica
        //public string? AcumaticaBaseUrl { get; set; }
        //public string? AcumaticaLoginName { get; set; }
        //public string? AcumaticaLoginPassword { get; set; }
        //public string? AcumaticaLoginEndpoint { get; set; }
        //public string? AcumaticaVendorEndpoint { get; set; }
        //public string? AcumaticaPurchaseOrderEndpoint { get; set; }
        //public string? AcumaticaBillEndpoint { get; set; }
        //public string? AcumaticaCheckEndpoint { get; set; }
        //public string? AcumaticaReceptionEndpoint { get; set; }
        //public int SyncFrequencyMinutes { get; set; }
        //public bool ExecuteSync { get; set; }

        //public string OwnerUserId { get; set; } = default!; // Owner user related with the AcumaticaSetting
    }
}
