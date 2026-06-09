using Azure.Core;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Suppliers.API.Data;
using Suppliers.API.Exceptions;
using Suppliers.API.Models;
using System.ComponentModel;

namespace Suppliers.API.Repositories.User
{

    public class UserRepository : Repository<ApplicationUser>, IUserRepository
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        public UserRepository(ApplicationDbContext context, UserManager<ApplicationUser> userManager) : base(context)
        {
            _context = context;
            _userManager = userManager;
        }

        // Implement specific methods for User entity

        public async Task<ApplicationUser> RegisterUserAsync(ApplicationUser user, string password)
        {
            var result = await _userManager.CreateAsync(user, password!);
            if (!result.Succeeded) 
            { 
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                throw new InvalidUserTypeException($"User creation failed: {errors}"); 
            }
            return user;
        }

        public async Task<ApplicationUser> UpdateUserAsync(ApplicationUser user)
        {
            var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                throw new InvalidUserTypeException($"User update failed: {errors}");
            }

            // Reload the user from the database to include related entities
            if (user is OwnerUser)
            {
                user = await _context.OwnerUsers
                    .Include(ou => ou.License)
                    .Include(ou => ou.AcumaticaSetting)
                    .FirstOrDefaultAsync(ou => ou.Id == user.Id) ?? user;
            }
            return user;
        }

        public async Task DeleteUserAsync(string userId)
        {
            var user = await _context.Users
               .FirstOrDefaultAsync(u => u.Id == userId);

            if (user == null)
            {
                throw new InvalidUserTypeException($"User with ID {userId} not found.");
            }

            var result = await _userManager.DeleteAsync(user);

            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                throw new InvalidUserTypeException($"User deletion failed: {errors}");
            }
        }

        public async Task<bool> EmailExistsAsync(string email)
        {
            var managedUser = await _userManager.FindByEmailAsync(email);
            return managedUser != null;
        }


        public async Task<ApplicationUser> AuthenticateUserAsync(string userNameOrEmail, string password)
        {
            var managedUser = await _userManager.FindByNameAsync(userNameOrEmail) 
                              ?? await _userManager.FindByEmailAsync(userNameOrEmail);

            if (managedUser == null)
            {
                throw new BadCredentialsException("Invalid user name or email.");
            }

            var isPasswordValid = await _userManager.CheckPasswordAsync(managedUser, password);

            if (!isPasswordValid)
            {
                throw new BadCredentialsException("Invalid password");
            }

            return managedUser;
        }

        public async Task<ApplicationUser?> GetOwnerUserAcumaticaSetting(string ownerUserId)
        {
            var ownerUser = await _context.OwnerUsers
                .Include(ou => ou.AcumaticaSetting)
                .FirstOrDefaultAsync(ou => ou.Id == ownerUserId);

            return ownerUser;
        }

        public async Task<ApplicationUser?> GetOwnerUserLicense(string ownerUserId)
        {
            var ownerUser = await _context.OwnerUsers
                .Include(ou => ou.License)
                .FirstOrDefaultAsync(ou => ou.Id == ownerUserId);

            return ownerUser;
        }

        public async Task<ApplicationUser?> GetUserById(string userId)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Id == userId);

            return user;
        }

        public async Task<ApplicationUser?> GetSupplierUserById(string supplierUserId)
        {
            var supplierUser = await _context.SupplierUsers
                .FirstOrDefaultAsync(u => u.Id == supplierUserId);

            return supplierUser;
        }

        public async Task<OwnerUser?> GetOwnerBySupplierId(string supplierUserId)
        {
            var supplierUser = await _context.SupplierUsers
                .Include(su => su.OwnerUser)
                .FirstOrDefaultAsync(u => u.Id == supplierUserId);

            return supplierUser?.OwnerUser;
        }

        public async Task<OwnerUser?> GetOwnerLicenseBySupplierId(string supplierUserId)
        {
            var supplierUser = await _context.SupplierUsers
                .Include(su => su.OwnerUser)
                    .ThenInclude(ou => ou!.License) // Add null-forgiving operator
                .FirstOrDefaultAsync(u => u.Id == supplierUserId);

            return supplierUser?.OwnerUser;
        }

        public async Task<OwnerUser?> GetOwnerLicenseByOwnerId(string ownerUserId)
        {
            var ownerUser = await _context.OwnerUsers
                    .Include(ou => ou!.License) // Add null-forgiving operator
                .FirstOrDefaultAsync(ou => ou.Id == ownerUserId);

            return ownerUser;
        }

        public async Task<ApplicationUser?> GetAdminUserById(string adminId)
        {
            var adminUser = await _context.AdminUsers
                .FirstOrDefaultAsync(u => u.Id == adminId);

            return adminUser;
        }

        public async Task<ApplicationUser?> GetOwnerUserById(string ownerId)
        {
            var ownerUser = await _context.OwnerUsers
                .FirstOrDefaultAsync(u => u.Id == ownerId);

            return ownerUser;
        }

        public async Task<ApplicationUser?> GetAdmin()
        {
            var adminUser = await _context.AdminUsers
                .FirstOrDefaultAsync();

            return adminUser;
        }

        public async Task<IEnumerable<OwnerUser>> GetAllOwnerUsersAsync()
        {
            var ownerUsers = await _context.OwnerUsers
                .Include(ou => ou.License)
                .Include(ou => ou.AcumaticaSetting)
                .Select(ou => new OwnerUser
                {
                    Id = ou.Id,
                    UserName = ou.UserName,
                    Email = ou.Email,
                    Address = ou.Address,
                    CompanyName = ou.CompanyName,
                    Rfc = ou.Rfc,
                    PhoneNumber = ou.PhoneNumber,
                    UserType = ou.UserType,
                    License = ou.License,
                    AcumaticaSetting = ou.AcumaticaSetting,
                })
                .ToListAsync();

            return ownerUsers;
        }
    }

}
