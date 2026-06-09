using FluentValidation;

namespace Suppliers.API.Features.Users.Commands.RegisterUser
{
    public class RegisterUserCommandValidator : AbstractValidator<RegisterUserCommand>
    {
        public RegisterUserCommandValidator()
        {
            RuleFor(x => x.User.UserName).NotEmpty().WithMessage("User name is required.");

            // Validate email format
            RuleFor(x => x.User.Email).NotEmpty().WithMessage("A valid email is required.").EmailAddress().WithMessage("A valid email is required.");

            // Validate password length
            RuleFor(x => x.User.Password).NotEmpty().WithMessage("Password is required.").MinimumLength(6).WithMessage("Password must contain at least 6 characters.");

            //RuleFor(x => x.User.CompanyName).NotEmpty().WithMessage("Company name is required.");

            //RuleFor(x => x.User.Address).NotEmpty().WithMessage("Address is required.");

            //RuleFor(x => x.User.PhoneNumber).NotEmpty().WithMessage("Phone number is required.");

            RuleFor(x => x.User.UserType).NotEmpty().WithMessage("User type is required.").Must(IsValidUserType).WithMessage("User type must be either 'Admin', 'Owner', or 'Supplier'.");

            //Validate that Suppliers have an Owner always 
            When(x => x.User.UserType == "Supplier", () =>
            {
                RuleFor(x => x.User.OwnerUserId).NotEmpty().WithMessage("Supplier users must have an owner.");
            });
        }
        private bool IsValidUserType(string userType) 
        { 
            var allowedUserTypes = new[] { "Admin", "Owner", "Supplier" };
            return allowedUserTypes.Contains(userType); 
        }
    }
}
