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

namespace Suppliers.API.Features.Users.Queries.GetOwners
{
    public class GeOwnersQueryHandler : IRequestHandler<GetOwnersQuery, OperationResult<IEnumerable<GetOwnerResponseDto>>>
    {
        private readonly IUserRepository _userRepository;

        public GeOwnersQueryHandler(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<OperationResult<IEnumerable<GetOwnerResponseDto>>> Handle(GetOwnersQuery request, CancellationToken cancellationToken)
        {
            var owners = await _userRepository.GetAllOwnerUsersAsync();

            var getOwnerResponseDtos = owners.Select(owner => new GetOwnerResponseDto
            {
                Id = owner.Id,
                UserName = owner.UserName!,
                Email = owner.Email!,
                Address = owner.Address!,
                Password = "",
                CompanyName = owner.CompanyName!,
                Rfc = owner.Rfc!,
                PhoneNumber = owner.PhoneNumber!,
                UserType = owner.UserType,
                AcumaticaSettingId = owner.AcumaticaSetting?.AcumaticaSettingId.ToString() ?? string.Empty,
                LicenseId = owner.License?.LicenseId.ToString() ?? string.Empty,
            });

            return OperationResult<IEnumerable<GetOwnerResponseDto>>.SuccessResult(getOwnerResponseDtos);
        }
    }
}
