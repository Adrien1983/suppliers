using MediatR;
using Suppliers.API.Common.Responses;
using Suppliers.API.Exceptions;
using Suppliers.API.Features.Users.Dtos;
using Suppliers.API.Repositories.User;
using System.ComponentModel;

namespace Suppliers.API.Features.Users.Queries.GetSupplierProfile
{
    public class GetSupplierProfileQueryHandler : IRequestHandler<GetSupplierProfileQuery, OperationResult<GetSupplierProfileResponseDto>>
    {
        private readonly IUserRepository _userRepository;
        public GetSupplierProfileQueryHandler(IUserRepository userRepository) 
        {
            _userRepository = userRepository;
        }

        public async Task<OperationResult<GetSupplierProfileResponseDto>> Handle(GetSupplierProfileQuery request, CancellationToken cancellationToken)
        {
            var supplierUser = await _userRepository.GetSupplierUserById(request.SupplierId);

            if (supplierUser == null)
            {
                throw new NotFoundException("The User was not found.");
            }

            var getSupplierProfileResponseDto = new GetSupplierProfileResponseDto
            {
                UserName = supplierUser.UserName,
                Email = supplierUser.Email,
                Address = supplierUser.Address,
                CompanyName = supplierUser.CompanyName,
                PhoneNumber = supplierUser.PhoneNumber,
                //Password = updatedUser.PasswordHash,
                Password = "",
                UserType = supplierUser.UserType,
                Id = supplierUser.Id
            };

            return OperationResult<GetSupplierProfileResponseDto>.SuccessResult(getSupplierProfileResponseDto);

        }
    }
}
