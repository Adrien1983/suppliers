using MediatR;
using Suppliers.API.Common.Responses;
using Suppliers.API.Features.Suppliers.Dtos;

namespace Suppliers.API.Features.Suppliers.Queries.GetDetails
{
    public class GetDetailsQuery : IRequest<OperationResult<GetDetailsResponseDto>>
    {
        public string SupplierUserId { get; set; } = default!;
    }
}
