using FluentValidation;

namespace Suppliers.API.Features.Users.Commands.ChangePassword
{
    public class ChangePasswordCommandValidator : AbstractValidator<ChangePasswordCommand>
    {
        public ChangePasswordCommandValidator()
        {
            // Validate password length only if the password is not null or empty
            RuleFor(x => x.User.Password)
                .MinimumLength(6).WithMessage("Password must contain at least 6 characters.")
                .When(x => !string.IsNullOrEmpty(x.User.Password));
        }
    }
}
