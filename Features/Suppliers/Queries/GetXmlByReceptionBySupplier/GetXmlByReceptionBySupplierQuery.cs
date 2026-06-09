using MediatR;
using Suppliers.API.Common.Responses;
using Suppliers.API.Features.AcumaticaSettings.Dtos;
using Suppliers.API.Features.Licenses.Dtos;
using Suppliers.API.Features.Suppliers.Dtos;

namespace Suppliers.API.Features.Suppliers.Queries.GetXmlByReceptionBySupplier
{
    public class GetXmlByReceptionBySupplierQuery : IRequest<OperationResult<GetXmlByReceptionBySupplierResponseDto>>
    {
        public string ReceptionId { get; set; } = default!;
    }
}
