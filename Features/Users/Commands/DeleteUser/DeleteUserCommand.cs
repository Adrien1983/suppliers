using MediatR;
using Suppliers.API.Common.Responses;
using Suppliers.API.Enums;
using Suppliers.API.Features.Licenses.Dtos;
using Suppliers.API.Features.Users.Dtos;
using System.ComponentModel.DataAnnotations;

namespace Suppliers.API.Features.Users.Commands.DeleteUser
{
    public class DeleteUserCommand : IRequest<OperationResult<bool>>
    {
        public string? UserId { get; set; }

    }
}
