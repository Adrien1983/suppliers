using MediatR;
using Suppliers.API.Common.Responses;
using Suppliers.API.Enums;
using Suppliers.API.Features.Licenses.Dtos;
using Suppliers.API.Features.Suppliers.Dtos;

namespace Suppliers.API.Features.Suppliers.Commands.UpdateReceptionBySupplier
{
    public class UpdateReceptionBySupplierCommand : IRequest<OperationResult<UpdateReceptionBySupplierResponseDto>>
    {

        public IFormFile File { get; set; } = default!;
        public string SupplierUserId { get; set; } = default!; // ID of the user associated with this document
        public string ReceptionId { get; set; } = default!;
    }
}
