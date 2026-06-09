using MediatR;
using Suppliers.API.Common.Responses;
using Suppliers.API.Exceptions;
using Suppliers.API.Features.Users.Dtos;
using Suppliers.API.Repositories.User;
using System.ComponentModel;

namespace Suppliers.API.Features.Users.Queries.GetOwnerLicense
{
    public class GetOwnerLicenseQueryHandler : IRequestHandler<GetOwnerLicenseQuery, OperationResult<GetOwnerLicenseResponseDto>>
    {
        private readonly IUserRepository _userRepository;
        public GetOwnerLicenseQueryHandler(IUserRepository userRepository) 
        {
            _userRepository = userRepository;
        }

        public async Task<OperationResult<GetOwnerLicenseResponseDto>> Handle(GetOwnerLicenseQuery request, CancellationToken cancellationToken)
        {
            var ownerUser = await _userRepository.GetOwnerLicenseByOwnerId(request.OwnerId);

            if (ownerUser == null)
            {
                throw new NotFoundException("The User was not found.");
            }

            var daysUntilExpiration = ownerUser.License?.ValidUntil != null
                ? (ownerUser.License.ValidUntil - DateTime.UtcNow).Days
                : (int?)null;

            var getOwnerLicenseResponseDto = new GetOwnerLicenseResponseDto
            {
                 ValidFrom = ownerUser.License?.ValidFrom,
                 ValidUntil = ownerUser.License?.ValidUntil,
                 Status = ownerUser.License?.Status,
                 DaysUntilExpiration = daysUntilExpiration
            };

            return OperationResult<GetOwnerLicenseResponseDto>.SuccessResult(getOwnerLicenseResponseDto);

        }
    }
}
