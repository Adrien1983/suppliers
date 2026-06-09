using MediatR;
using Suppliers.API.Common.Responses;
using Suppliers.API.Enums;
using Suppliers.API.Features.Licenses.Dtos;
using Suppliers.API.Features.Users.Dtos;
using System.ComponentModel.DataAnnotations;

namespace Suppliers.API.Features.Users.Commands.RegisterUser
{
    public class RegisterUserCommand : IRequest<OperationResult<RegisterUserResponseDto>>
    {
        public RegisterUserInputDto User { get; }
        public RegisterUserCommand(RegisterUserInputDto user) { User = user; }
    }
}
