using MediatR;
using Suppliers.API.Common.Responses;
using Suppliers.API.Data;
using Suppliers.API.Exceptions;
using Suppliers.API.Features.Licenses.Dtos;
using Suppliers.API.Features.Users.Dtos;
using Suppliers.API.Models;
using Suppliers.API.Repositories.License;
using Suppliers.API.Repositories.User;
using System.Threading;
using System.Threading.Tasks;

namespace Suppliers.API.Features.Licenses.Commands.UpdateLicense
{
    public class UpdateLicenseCommandHandler : IRequestHandler<UpdateLicenseCommand, OperationResult<UpdateLicenseResponseDto>>
    {
        private readonly IUserRepository _userRepository;
        private readonly ILicenseRepository _licenseRepository;

        public UpdateLicenseCommandHandler(IUserRepository userRepository, ILicenseRepository licenseRepository)
        {
            _userRepository = userRepository;
            _licenseRepository = licenseRepository;
        }

        public async Task<OperationResult<UpdateLicenseResponseDto>> Handle(UpdateLicenseCommand request, CancellationToken cancellationToken)
        {
            var userInDb = await _userRepository.GetByIdAsync(request.OwnerUserId);

            if (userInDb is null)
            {
                throw new NotFoundException("The User was not found.");
            }

            if (userInDb is OwnerUser ownerUser)
            {
                var license = await _licenseRepository.GetLicenseByOwnerUserIdAsync(ownerUser.Id);
                if (license == null) 
                {
                    throw new NotFoundException("License not found.");
                }

                // Update the license details
                if (request.Status == "Active")
                {
                    license.ValidFrom = request.ValidFrom;
                    license.ValidUntil = request.ValidUntil;
                }
                license.Status = request.Status;

                try
                {
                    await _licenseRepository.UpdateAsync(license);
                }
                catch (Exception ex)
                {
                    throw new DatabaseException(ex.Message);
                }

                var updateLicenseResponseDto = new UpdateLicenseResponseDto
                {
                    OwnerUserId = license.OwnerUserId,
                    OwnerUserName = license.OwnerUser?.UserName ?? string.Empty,
                    ValidFrom = license.ValidFrom,
                    ValidUntil = license.ValidUntil,
                    LicenseId = license.LicenseId.ToString(),
                    Status = license.Status,
                    DaysUntilExpiration = (license.ValidUntil - DateTime.UtcNow).Days
                };

                return OperationResult<UpdateLicenseResponseDto>.SuccessResult(updateLicenseResponseDto, "License updated successfully.");
            }
            else
            {
                // The user is not of type OwnerUser
                throw new InvalidUserTypeException("The license must be associated with a user of type Owner.");
            }
        }
    }
}
