using MediatR;
using Suppliers.API.Common.Responses;
using Suppliers.API.Features.AcumaticaSettings.Dtos;
using Suppliers.API.Features.Licenses.Dtos;
using Suppliers.API.Features.Owners.Dtos;
using Suppliers.API.Features.Suppliers.Dtos;

namespace Suppliers.API.Features.Owners.Queries.GetXmlByReceptionByOwner
{
    public class GetXmlByReceptionByOwnerQuery : IRequest<OperationResult<GetXmlByReceptionByOwnerResponseDto>>
    {
        public string ReceptionId { get; set; } = default!;
    }
}
