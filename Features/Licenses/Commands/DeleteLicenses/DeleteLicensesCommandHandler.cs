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

namespace Suppliers.API.Features.Licenses.Commands.DeleteLicenses
{
    public class DeleteLicensesCommandHandler : IRequestHandler<DeleteLicensesCommand, OperationResult<bool>>
    {
        private readonly ILicenseRepository _licenseRepository;

        public DeleteLicensesCommandHandler(ILicenseRepository licenseRepository)
        {
            _licenseRepository = licenseRepository;
        }

        public async Task<OperationResult<bool>> Handle(DeleteLicensesCommand request, CancellationToken cancellationToken)
        {
            foreach (var ownerUserId in request.OwnerUserIds)
            {
                var license = await _licenseRepository.GetLicenseByOwnerUserIdAsync(ownerUserId);
                if (license != null)
                {
                    await _licenseRepository.DeleteAsync(license.LicenseId);
                }
            }

            return OperationResult<bool>.SuccessResult(true);
        }
    }
}
