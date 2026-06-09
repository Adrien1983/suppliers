using MediatR;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Suppliers.API.Common.Responses;
using Suppliers.API.Exceptions;
using Suppliers.API.Features.Users.Commands;
using Suppliers.API.Features.Users.Dtos;
using Suppliers.API.Models;
using Suppliers.API.Repositories.License;
using Suppliers.API.Repositories.User;
using Suppliers.API.Services;

namespace Suppliers.API.Features.Users.Queries.GetToken
{
    public class GetTokenQueryHandler : IRequestHandler<GetTokenQuery, OperationResult<GetTokenResponseDto>>
    {
        private readonly IUserRepository _userRepository;
        private readonly ILicenseRepository _licenseRepository;
        private readonly ITokenService _tokenService;

        public GetTokenQueryHandler(IUserRepository userRepository, ILicenseRepository licenseRepository, ITokenService tokenService)
        {
            _userRepository = userRepository;
            _licenseRepository = licenseRepository;
            _tokenService = tokenService;
        }

        public async Task<OperationResult<GetTokenResponseDto>> Handle(GetTokenQuery request, CancellationToken cancellationToken)
        {
            //var authUser = await _userRepository.AuthenticateUserAsync(request.UserNameOrEmail, request.Password);

            var authUser = await _userRepository.AuthenticateUserAsync(request.User.Email, request.User.Password);

            //Check licence for Owners and Suppliers users
            if (authUser is not AdminUser)
            {
                OwnerUser? owner = null;
                if (authUser is OwnerUser ownerUser)
                {
                    owner = ownerUser;
                }
                else if (authUser is SupplierUser supplierUser)
                {
                    owner = (OwnerUser?)await _userRepository.GetByIdAsync(supplierUser.OwnerUserId);
                    //owner = supplierUser.OwnerUser;
                }

                if(owner == null) 
                {
                    throw new CustomException("The Owner must exist.Please contact the administrator.");
                }
                else
                {
                    var license = await _licenseRepository.GetLicenseByOwnerUserIdAsync(owner.Id);
                    if (license == null) 
                    { 
                        throw new ExpiredLicenseException("The license for this user does not exist. Please contact the administrator."); 
                    } 
                    else if (license.Status == "Revoked") 
                    { 
                        throw new ExpiredLicenseException("The license for this user has been Revoked. Please contact the administrator."); 
                    } 
                    else if (license.ValidUntil.Date < DateTime.Now.Date) 
                    { 
                        license.Status = "Expired"; 
                        await _licenseRepository.UpdateAsync(license);
                        throw new ExpiredLicenseException("The license for this user has Expired. Please contact the administrator."); 
                    }
                }
            }

            var accessToken = _tokenService.CreateToken(authUser);
            //await _context.SaveChangesAsync();

            var getTokenResponseDto = new GetTokenResponseDto
            {
                Username = authUser.UserName!,
                Email = authUser.Email!,
                Token = accessToken,
            };

            return OperationResult<GetTokenResponseDto>.SuccessResult(getTokenResponseDto, "User authenticated successfully.");
        }
    }
}
