using MediatR;
using Suppliers.API.Common.Responses;
using Suppliers.API.Features.AcumaticaSettings.Dtos;
using Suppliers.API.Features.Licenses.Dtos;
using Suppliers.API.Features.Owners.Dtos;
using Suppliers.API.Features.Suppliers.Dtos;

namespace Suppliers.API.Features.Owners.Queries.GetReceptionsByOwner
{
    public class GetReceptionsByOwnerQuery : IRequest<OperationResult<IEnumerable<GetReceptionsByOwnerResponseDto>>>
    {
        public string OwnerUserId { get; set; } = default!;
    }
}
