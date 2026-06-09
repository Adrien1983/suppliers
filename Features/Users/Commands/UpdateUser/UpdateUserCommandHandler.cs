using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.SqlClient;
using Suppliers.API.Common.Responses;
using Suppliers.API.Exceptions;
using Suppliers.API.Features.Licenses.Dtos;
using Suppliers.API.Features.Users.Dtos;
using Suppliers.API.Models;
using Suppliers.API.Repositories.User;

namespace Suppliers.API.Features.Users.Commands.UpdateUser
{
    public class UpdateUserCommandHandler : IRequestHandler<UpdateUserCommand, OperationResult<UpdateUserResponseDto>>
    {
        private readonly IUserRepository _userRepository;

        public UpdateUserCommandHandler(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<OperationResult<UpdateUserResponseDto>> Handle(UpdateUserCommand request, CancellationToken cancellationToken)
        {
            ApplicationUser? registeredUser = null;

            if(request.User.UserType == "Owner")
            {
                registeredUser = await _userRepository.GetOwnerUserById(request.User.Id!);
            }
            if(request.User.UserType == "Admin")
            {
                registeredUser = await _userRepository.GetAdminUserById(request.User.Id!);
            }
            if (request.User.UserType == "Supplier")
            {
                registeredUser = await _userRepository.GetSupplierUserById(request.User.Id!);
            }

            if (registeredUser == null)
            {
                throw new NotFoundException("The User was not found.");
            }

            registeredUser.UserName = request.User.UserName;
            registeredUser.Email = request.User.Email;
            registeredUser.Address = request.User.Address;
            registeredUser.CompanyName = request.User.CompanyName;
            registeredUser.Rfc = request.User.Rfc;
            registeredUser.PhoneNumber = request.User.PhoneNumber;
            registeredUser.UserType = request.User.UserType!;
            registeredUser.UpdatedAt = DateTime.UtcNow;

            if (!string.IsNullOrEmpty(request.User.Password))
                registeredUser.PasswordHash = new PasswordHasher<ApplicationUser>().HashPassword(registeredUser, request.User.Password!);

            var updatedUser = await _userRepository.UpdateUserAsync(registeredUser);

            var updateUserResponseDto = new UpdateUserResponseDto
            {
                UserName = updatedUser.UserName,
                Email = updatedUser.Email,
                Address = updatedUser.Address,
                CompanyName = updatedUser.CompanyName,
                Rfc = updatedUser.Rfc,
                PhoneNumber = updatedUser.PhoneNumber,
                //Password = updatedUser.PasswordHash,
                Password = "",
                UserType = updatedUser.UserType,
                Id = updatedUser.Id,
                AcumaticaSettingId = updatedUser is OwnerUser ownerUser && ownerUser.AcumaticaSetting != null
                ? ownerUser.AcumaticaSetting.AcumaticaSettingId.ToString()
                : string.Empty,
                LicenseId = updatedUser is OwnerUser ownerUserWithLicense && ownerUserWithLicense.License != null
                ? ownerUserWithLicense.License.LicenseId.ToString()
                : string.Empty
            };

            return OperationResult<UpdateUserResponseDto>.SuccessResult(updateUserResponseDto, "User created successfully.");
        }
    }
}
