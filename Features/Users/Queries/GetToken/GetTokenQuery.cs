using MediatR;
using Suppliers.API.Common.Responses;
using Suppliers.API.Features.Users.Dtos;

namespace Suppliers.API.Features.Users.Queries.GetToken
{
    public class GetTokenQuery: IRequest<OperationResult<GetTokenResponseDto>>
    {
        public GetTokenInputDto User { get; }
        public GetTokenQuery(GetTokenInputDto user) { User = user; }
    }
}
