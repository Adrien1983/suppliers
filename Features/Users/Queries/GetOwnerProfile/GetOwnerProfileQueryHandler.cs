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

namespace Suppliers.API.Features.Users.Queries.GetOwnerProfile
{
    public class GetOwnerProfileQueryHandler : IRequestHandler<GetOwnerProfileQuery, OperationResult<GetOwnerProfileResponseDto>>
    {
        private readonly IUserRepository _userRepository;
        public GetOwnerProfileQueryHandler(IUserRepository userRepository) 
        {
            _userRepository = userRepository;
        }

        public async Task<OperationResult<GetOwnerProfileResponseDto>> Handle(GetOwnerProfileQuery request, CancellationToken cancellationToken)
        {
            var ownerUser = await _userRepository.GetOwnerUserById(request.OwnerId);

            if (ownerUser == null)
            {
                throw new NotFoundException("The User was not found.");
            }

            var getOwnerProfileResponseDto = new GetOwnerProfileResponseDto
            {
                UserName = ownerUser.UserName,
                Email = ownerUser.Email,
                Address = ownerUser.Address,
                CompanyName = ownerUser.CompanyName,
                PhoneNumber = ownerUser.PhoneNumber,
                //Password = updatedUser.PasswordHash,
                Password = "",
                UserType = ownerUser.UserType,
                Id = ownerUser.Id
            };

            return OperationResult<GetOwnerProfileResponseDto>.SuccessResult(getOwnerProfileResponseDto);

        }
    }
}
