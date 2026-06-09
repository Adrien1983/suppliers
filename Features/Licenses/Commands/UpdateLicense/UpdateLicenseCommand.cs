using MediatR;
using Suppliers.API.Common.Responses;
using Suppliers.API.Enums;
using Suppliers.API.Features.Licenses.Dtos;

namespace Suppliers.API.Features.Licenses.Commands.UpdateLicense
{
    public class UpdateLicenseCommand : IRequest<OperationResult<UpdateLicenseResponseDto>>
    {
        public DateTime ValidFrom { get; set; }
        public DateTime ValidUntil { get; set; }
        public string Status { get; set; } = default!; //The Status should be always Active or Revoked when update. Expired Status is managed by the backend
        public string? OwnerUserId { get; set; }  // ID of the user associated with this license
    }
}
