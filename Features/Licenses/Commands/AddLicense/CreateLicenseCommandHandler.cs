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

namespace Suppliers.API.Features.Licenses.Commands.AddLicense
{
    public class CreateLicenseCommandHandler : IRequestHandler<CreateLicenseCommand, OperationResult<CreateLicenseResponseDto>>
    {
        private readonly IUserRepository _userRepository;
        private readonly ILicenseRepository _licenseRepository;

        public CreateLicenseCommandHandler(IUserRepository userRepository, ILicenseRepository licenseRepository)
        {
            _userRepository = userRepository;
            _licenseRepository = licenseRepository;
        }

        public async Task<OperationResult<CreateLicenseResponseDto>> Handle(CreateLicenseCommand request, CancellationToken cancellationToken)
        {
            //var userInDb = await _userRepository.GetByIdAsync(request.OwnerUserId);
            var userInDb = await _userRepository.GetOwnerUserLicense(request.OwnerUserId);

            if (userInDb is null)
            {
                throw new NotFoundException("The User was not found.");
            }

            if (userInDb is OwnerUser ownerUser)
            {

                // Check if a License already exists for this owner                
                if (ownerUser.License != null)
                {
                    throw new InvalidOperationException("An Acumatica setting already exists for this owner.");
                }
                var license = new License
                {
                    CreatedAt = DateTime.UtcNow,
                    ValidFrom = request.ValidFrom,
                    ValidUntil = request.ValidUntil,
                    Status = "Active",
                    OwnerUser = ownerUser
                };

                try
                {
                    await _licenseRepository.AddAsync(license);
                }
                catch (Exception ex) 
                {
                    throw new DatabaseException(ex.Message);
                }

                var createLicenseResponseDto = new CreateLicenseResponseDto
                {
                    OwnerUserId = license.OwnerUserId,
                    OwnerUserName = license.OwnerUser?.UserName ?? string.Empty,
                    ValidFrom = license.ValidFrom,
                    ValidUntil = license.ValidUntil,
                    LicenseId = license.LicenseId.ToString(),
                    Status = license.Status,
                    DaysUntilExpiration = (license.ValidUntil - DateTime.UtcNow).Days
                };

                return OperationResult<CreateLicenseResponseDto>.SuccessResult(createLicenseResponseDto, "License created successfully.");
            }
            else
            {
                // The user is not of type OwnerUser
                throw new InvalidUserTypeException("The license must be associated with a user of type Owner.");
            }
        }
    }
}
