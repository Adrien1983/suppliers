using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.SqlClient;
using Suppliers.API.Common.Responses;
using Suppliers.API.Exceptions;
using Suppliers.API.Features.Licenses.Dtos;
using Suppliers.API.Features.Users.Dtos;
using Suppliers.API.Models;
using Suppliers.API.Repositories.User;

namespace Suppliers.API.Features.Users.Commands.ChangePassword
{
    public class ChangePasswordCommandHandler : IRequestHandler<ChangePasswordCommand, OperationResult<bool>>
    {
        private readonly IUserRepository _userRepository;

        public ChangePasswordCommandHandler(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<OperationResult<bool>> Handle(ChangePasswordCommand request, CancellationToken cancellationToken)
        {
            ApplicationUser? registeredUser = null;

            registeredUser = await _userRepository.GetUserById(request.User.Id!);

            if (registeredUser == null)
            {
                throw new NotFoundException("The User was not found.");
            }

            registeredUser.UpdatedAt = DateTime.UtcNow;

            //if (!string.IsNullOrEmpty(request.User.Password))
            registeredUser.PasswordHash = new PasswordHasher<ApplicationUser>().HashPassword(registeredUser, request.User.Password!);

            var updatedUser = await _userRepository.UpdateUserAsync(registeredUser);

            return OperationResult<bool>.SuccessResult(true, "Password change successful");
        }
    }
}
