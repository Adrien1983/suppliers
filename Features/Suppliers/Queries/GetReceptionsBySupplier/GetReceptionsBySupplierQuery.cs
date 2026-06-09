using MediatR;
using Suppliers.API.Common.Responses;
using Suppliers.API.Features.AcumaticaSettings.Dtos;
using Suppliers.API.Features.Licenses.Dtos;
using Suppliers.API.Features.Suppliers.Dtos;

namespace Suppliers.API.Features.Suppliers.Queries.GetReceptionsBySupplier
{
    public class GetReceptionsBySupplierQuery : IRequest<OperationResult<IEnumerable<GetReceptionsBySupplierResponseDto>>>
    {
        public string SupplierUserId { get; set; } = default!;
    }
}
