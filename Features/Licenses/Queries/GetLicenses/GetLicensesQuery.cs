using MediatR;
using Suppliers.API.Common.Responses;
using Suppliers.API.Features.Licenses.Dtos;

namespace Suppliers.API.Features.Licenses.Queries.GetLicenses
{
    public class GetLicensesQuery : IRequest<OperationResult<IEnumerable<GetLicenseResponseDto>>>
    {

    }
}
