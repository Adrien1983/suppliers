using MediatR;
using Suppliers.API.Common.Responses;
using Suppliers.API.Features.AcumaticaSettings.Dtos;
using Suppliers.API.Features.Settings.Dtos;
using System.ComponentModel.DataAnnotations.Schema;

namespace Suppliers.API.Features.Settings.Commands.AddSetting
{
    public class CreateSettingCommand : IRequest<OperationResult<CreateSettingResponseDto>>
    {
        public string? SatUuidValidationUrl { get; set; }
    }
}
