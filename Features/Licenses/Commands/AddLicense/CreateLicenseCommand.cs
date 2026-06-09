using MediatR;
using Suppliers.API.Common.Responses;
using Suppliers.API.Enums;
using Suppliers.API.Features.Licenses.Dtos;

namespace Suppliers.API.Features.Licenses.Commands.AddLicense
{
    public class CreateLicenseCommand : IRequest<OperationResult<CreateLicenseResponseDto>>
    {
        public DateTime ValidFrom { get; set; }
        public DateTime ValidUntil { get; set; }
        //public string Status { get; set; } = default!; //The Status should be always Active when create
        public string? OwnerUserId { get; set; }  // ID of the user associated with this license
    }
}
