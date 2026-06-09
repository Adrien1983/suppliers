using MediatR;
using Suppliers.API.Common.Responses;
using Suppliers.API.Enums;
using Suppliers.API.Features.Licenses.Dtos;
using Suppliers.API.Features.Users.Dtos;
using System.ComponentModel.DataAnnotations;

namespace Suppliers.API.Features.Users.Commands.ChangePassword
{
    public class ChangePasswordCommand : IRequest<OperationResult<bool>>
    {
        public ChangePasswordInputDto User { get; }
        public ChangePasswordCommand(ChangePasswordInputDto user) { User = user; }

    }
}
