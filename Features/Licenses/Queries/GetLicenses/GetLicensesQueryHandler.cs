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

namespace Suppliers.API.Features.Licenses.Queries.GetLicenses
{
    public class GetLicensesQueryHandler : IRequestHandler<GetLicensesQuery, OperationResult<IEnumerable<GetLicenseResponseDto>>>
    {
        private readonly ILicenseRepository _licenseRepository;

        public GetLicensesQueryHandler(ILicenseRepository licenseRepository)
        {
            _licenseRepository = licenseRepository;
        }

        public async Task<OperationResult<IEnumerable<GetLicenseResponseDto>>> Handle(GetLicensesQuery request, CancellationToken cancellationToken)
        {
            var licenses = await _licenseRepository.GetLicensesAsync();

            var getLicenseResponseDtos = licenses.Select(license => new GetLicenseResponseDto
            {
                OwnerUserId = license.OwnerUserId,
                OwnerUserName = license.OwnerUser?.UserName ?? string.Empty,
                ValidFrom = license.ValidFrom,
                ValidUntil = license.ValidUntil,
                LicenseId = license.LicenseId.ToString(),
                Status = license.Status,
                DaysUntilExpiration = (license.ValidUntil - DateTime.UtcNow).Days
            });

            return OperationResult<IEnumerable<GetLicenseResponseDto>>.SuccessResult(getLicenseResponseDtos);
        }
    }
}
