using MediatR;
using Suppliers.API.Common.Responses;
using Suppliers.API.Enums;
using Suppliers.API.Features.Licenses.Dtos;
using Suppliers.API.Features.Users.Dtos;
using System.ComponentModel.DataAnnotations;

namespace Suppliers.API.Features.Users.Commands.UpdateUser
{
    public class UpdateUserCommand : IRequest<OperationResult<UpdateUserResponseDto>>
    {
        public UpdateUserInputDto User { get; }
        public UpdateUserCommand(UpdateUserInputDto user) { User = user; }

    }
}
