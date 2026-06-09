using MediatR;
using Microsoft.AspNetCore.Identity;
using Suppliers.API.Common.Responses;
using Suppliers.API.Exceptions;
using Suppliers.API.Features.AcumaticaSync.Commands;
using Suppliers.API.Features.Licenses.Dtos;
using Suppliers.API.Features.Suppliers.Dtos;
using Suppliers.API.Features.Users.Dtos;
using Suppliers.API.Models;
using Suppliers.API.Repositories.AcumaticaSupplierData;
using Suppliers.API.Repositories.Bill;
using Suppliers.API.Repositories.PurchaseOrder;
using Suppliers.API.Repositories.User;
using System.ComponentModel;

namespace Suppliers.API.Features.Users.Queries.GetAdmin
{
    public class GetAdminQueryHandler : IRequestHandler<GetAdminQuery, OperationResult<GetAdminResponseDto>>
    {
        private readonly IUserRepository _userRepository;
        public GetAdminQueryHandler(IUserRepository userRepository) 
        {
            _userRepository = userRepository;
        }

        public async Task<OperationResult<GetAdminResponseDto>> Handle(GetAdminQuery request, CancellationToken cancellationToken)
        {
            var adminUser = await _userRepository.GetAdmin();

            if (adminUser == null)
            {
                throw new NotFoundException("The User was not found.");
            }

            var getAdminResponseDto = new GetAdminResponseDto
            {
                UserName = adminUser.UserName!,
                Email = adminUser.Email!,
                Address = adminUser.Address!,
                CompanyName = adminUser.CompanyName!,
                PhoneNumber = adminUser.PhoneNumber!
            };

            return OperationResult<GetAdminResponseDto>.SuccessResult(getAdminResponseDto);

        }
    }
}
