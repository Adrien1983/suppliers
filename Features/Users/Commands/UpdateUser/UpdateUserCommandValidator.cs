using FluentValidation;

namespace Suppliers.API.Features.Users.Commands.UpdateUser
{
    public class UpdateUserCommandValidator : AbstractValidator<UpdateUserCommand>
    {
        public UpdateUserCommandValidator()
        {
            RuleFor(x => x.User.UserName).NotEmpty().WithMessage("User name is required.");

            // Validate email format
            RuleFor(x => x.User.Email).NotEmpty().WithMessage("A valid email is required.").EmailAddress().WithMessage("A valid email is required.");

            // Validate password length only if the password is not null or empty
            //RuleFor(x => x.User.Password)
            //    .MinimumLength(6).WithMessage("Password must contain at least 6 characters.")
            //    .When(x => !string.IsNullOrEmpty(x.User.Password));


            //RuleFor(x => x.User.CompanyName).NotEmpty().WithMessage("Company name is required.");

            //RuleFor(x => x.User.Address).NotEmpty().WithMessage("Address is required.");

            //RuleFor(x => x.User.PhoneNumber).NotEmpty().WithMessage("Phone number is required.");

            RuleFor(x => x.User.UserType).NotEmpty().WithMessage("User type is required.").Must(IsValidUserType).WithMessage("User type must be either 'Admin', 'Owner', or 'Supplier'.");

            RuleFor(x => x.User.Id).NotEmpty().WithMessage("Id is required.");
        }
        private bool IsValidUserType(string userType) 
        { 
            var allowedUserTypes = new[] { "Admin", "Owner", "Supplier" };
            return allowedUserTypes.Contains(userType); 
        }
    }
}
