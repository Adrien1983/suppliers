using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.SqlClient;
using Suppliers.API.Common.Responses;
using Suppliers.API.Exceptions;
using Suppliers.API.Features.Licenses.Dtos;
using Suppliers.API.Features.Users.Dtos;
using Suppliers.API.Models;
using Suppliers.API.Repositories.User;

namespace Suppliers.API.Features.Users.Commands.RegisterUser
{
    public class RegisterUserCommandHandler : IRequestHandler<RegisterUserCommand, OperationResult<RegisterUserResponseDto>>
    {
        private readonly IUserRepository _userRepository;

        public RegisterUserCommandHandler(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<OperationResult<RegisterUserResponseDto>> Handle(RegisterUserCommand request, CancellationToken cancellationToken)
        {
            var dateTime = DateTime.UtcNow;
            ApplicationUser user;
            switch (request.User.UserType)
            {
                case "Admin":
                    user = new AdminUser { UserName = request.User.UserName, Email = request.User.Email, CompanyName = request.User.CompanyName!, Address = request.User.Address!, PhoneNumber = request.User.PhoneNumber, CreatedAt = dateTime, UpdatedAt = dateTime};
                    break;

                case "Owner":
                    user = new OwnerUser { UserName = request.User.UserName, Email = request.User.Email, CompanyName = request.User.CompanyName!, Address = request.User.Address!, Rfc = request.User.Rfc, PhoneNumber = request.User.PhoneNumber, CreatedAt = dateTime, UpdatedAt = dateTime };
                    break;

                case "Supplier":
                    var userInDb = await _userRepository.GetByIdAsync(request.User.OwnerUserId!);

                    if (userInDb is null)
                        throw new NotFoundException("The User was not found.");

                    if (userInDb is OwnerUser)
                        user = new SupplierUser { UserName = request.User.UserName, Email = request.User.Email, CompanyName = request.User.CompanyName!, Address = request.User.Address!, OwnerUserId = request.User.OwnerUserId!, PhoneNumber = request.User.PhoneNumber, CreatedAt = dateTime, UpdatedAt = dateTime };
                    else
                        throw new InvalidUserTypeException("The supplier must be associated with a user of type Owner.");
                    
                    break;

                default:
                    throw new InvalidUserTypeException("The specified user type is invalid.");
            }

            var registeredUser = await _userRepository.RegisterUserAsync(user, request.User.Password!);

            var registerUserResponseDto = new RegisterUserResponseDto
            {
                UserName = registeredUser.UserName,
                Email = registeredUser.Email,
                Address = registeredUser.Address,
                CompanyName = registeredUser.CompanyName,
                Rfc = registeredUser.Rfc,
                PhoneNumber = registeredUser.PhoneNumber,
                //Password = registeredUser.PasswordHash,
                Password = "",
                UserType = registeredUser.UserType,
                Id = registeredUser.Id
            };

            return OperationResult<RegisterUserResponseDto>.SuccessResult(registerUserResponseDto, "User created successfully.");
        }
    }
}
