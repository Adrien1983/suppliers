using MediatR;
using Suppliers.API.Common.Responses;
using Suppliers.API.Enums;
using Suppliers.API.Features.Licenses.Dtos;
using Suppliers.API.Features.Owners.Dtos;
using Suppliers.API.Features.Suppliers.Dtos;

namespace Suppliers.API.Features.Owners.Commands.UpdateReceptionByOwner
{
    public class UpdateReceptionByOwnerCommand : IRequest<OperationResult<UpdateReceptionByOwnerResponseDto>>
    {

        public IFormFile File { get; set; } = default!;
        public string OwnerUserId { get; set; } = default!;
        public string ReceptionId { get; set; } = default!;
    }
}
