using MediatR;
using Suppliers.API.Common.Responses;
using Suppliers.API.Features.AcumaticaSettings.Dtos;
using Suppliers.API.Features.Licenses.Dtos;

namespace Suppliers.API.Features.AcumaticaSettings.Queries.GetAcumaticaSettingByOwner
{
    public class GetAcumaticaSettingByOwnerQuery : IRequest<OperationResult<GetAcumaticaSettingResponseDto>>
    {
        public string OwnerUserId { get; set; } = default!; // ID of the user associated with this Acumatica setting
    }
}
