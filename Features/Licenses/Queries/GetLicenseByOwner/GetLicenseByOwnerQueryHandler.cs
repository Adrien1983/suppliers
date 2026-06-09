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

namespace Suppliers.API.Features.Licenses.Queries.GetLicenseByOwner
{
    public class GetLicenseByOwnerQueryHandler : IRequestHandler<GetLicenseByOwnerQuery, OperationResult<GetLicenseResponseDto>>
    {
        private readonly IUserRepository _userRepository;
        private readonly ILicenseRepository _licenseRepository;

        public GetLicenseByOwnerQueryHandler(IUserRepository userRepository, ILicenseRepository licenseRepository)
        {
            _userRepository = userRepository;
            _licenseRepository = licenseRepository;
        }

        public async Task<OperationResult<GetLicenseResponseDto>> Handle(GetLicenseByOwnerQuery request, CancellationToken cancellationToken)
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

                var getLicenseResponseDto = new GetLicenseResponseDto
                {
                    OwnerUserId = license.OwnerUserId,
                    ValidFrom = license.ValidFrom,
                    ValidUntil = license.ValidUntil,
                    LicenseId = license.LicenseId.ToString(),
                    Status = license.Status,
                };

                return OperationResult<GetLicenseResponseDto>.SuccessResult(getLicenseResponseDto);
            }
            else
            {
                // The user is not of type OwnerUser
                throw new InvalidUserTypeException("The license must be associated with a user of type Owner.");
            }
        }
    }
}
