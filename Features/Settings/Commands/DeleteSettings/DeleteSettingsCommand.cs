using MediatR;
using Suppliers.API.Common.Responses;
using Suppliers.API.Enums;
using Suppliers.API.Features.Licenses.Dtos;

namespace Suppliers.API.Features.Settings.Commands.DeleteSettings
{
    public class DeleteSettingsCommand : IRequest<OperationResult<bool>>
    {
        public List<string> SettingIds { get; set; } = new List<string>();
    }
}
