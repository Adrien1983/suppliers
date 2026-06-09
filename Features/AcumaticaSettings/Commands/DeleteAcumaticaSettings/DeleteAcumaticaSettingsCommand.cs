using MediatR;
using Suppliers.API.Common.Responses;
using Suppliers.API.Enums;
using Suppliers.API.Features.Licenses.Dtos;

namespace Suppliers.API.Features.AcumaticaSettings.Commands.DeleteAcumaticaSettings
{
    public class DeleteAcumaticaSettingsCommand : IRequest<OperationResult<bool>>
    {
        public List<string> OwnerUserIds { get; set; } = new List<string>();
    }
}
