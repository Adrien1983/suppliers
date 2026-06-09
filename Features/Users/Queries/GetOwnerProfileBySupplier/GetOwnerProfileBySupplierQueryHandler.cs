using MediatR;
using Suppliers.API.Common.Responses;
using Suppliers.API.Exceptions;
using Suppliers.API.Features.Users.Dtos;
using Suppliers.API.Repositories.User;
using System.ComponentModel;

namespace Suppliers.API.Features.Users.Queries.GetOwnerProfileBySupplier
{
    public class GetOwnerProfileBySupplierQueryHandler : IRequestHandler<GetOwnerProfileBySupplierQuery, OperationResult<GetOwnerProfileBySupplierResponseDto>>
    {
        private readonly IUserRepository _userRepository;
        public GetOwnerProfileBySupplierQueryHandler(IUserRepository userRepository) 
        {
            _userRepository = userRepository;
        }

        public async Task<OperationResult<GetOwnerProfileBySupplierResponseDto>> Handle(GetOwnerProfileBySupplierQuery request, CancellationToken cancellationToken)
        {
            var ownerUser = await _userRepository.GetOwnerBySupplierId(request.SupplierId);

            if (ownerUser == null)
            {
                throw new NotFoundException("The User was not found.");
            }

            var getOwnerProfileBySupplierResponseDto = new GetOwnerProfileBySupplierResponseDto
            {
                UserName = ownerUser.UserName,
                Email = ownerUser.Email,
                Address = ownerUser.Address,
                CompanyName = ownerUser.CompanyName,
                PhoneNumber = ownerUser.PhoneNumber,
                //Password = "",
                //UserType = ownerUser.UserType,
                //Id = ownerUser.Id
            };

            return OperationResult<GetOwnerProfileBySupplierResponseDto>.SuccessResult(getOwnerProfileBySupplierResponseDto);

        }
    }
}
