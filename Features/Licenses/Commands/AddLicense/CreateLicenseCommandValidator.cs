using FluentValidation;
using Suppliers.API.Features.Users.Commands.RegisterUser;
using System.Globalization;

namespace Suppliers.API.Features.Licenses.Commands.AddLicense
{
    public class CreateLicenseCommandValidator : AbstractValidator<CreateLicenseCommand>
    {
        public CreateLicenseCommandValidator() 
        {
            RuleFor(x => x.ValidFrom).NotEmpty().WithMessage("ValidFrom is required.")
                .Must(BeAValidDate).WithMessage("ValidFrom must be a valid date in the format yyyy-MM-dd.");

            // Ensure ValidUntil is greater than ValidFrom and greater than today
            RuleFor(x => x.ValidUntil)
                .NotEmpty().WithMessage("ValidUntil is required.")
                .Must(BeAValidDate).WithMessage("ValidUntil must be a valid date in the format yyyy-MM-dd.")
                .Must((command, validUntil) => validUntil.Date >= command.ValidFrom.Date).WithMessage("ValidUntil must be greater or equal than ValidFrom.")
                .Must(validUntil => validUntil.Date >= DateTime.Now.Date).WithMessage("ValidUntil must be greater or equal than today.");

            RuleFor(x => x.OwnerUserId).NotEmpty().WithMessage("OwnerUserId is required.");
        }

        private bool BeAValidDate(DateTime date)
        { 
            // Check if the date is in the format yyyy-MM-dd
            DateTime tempDate; 
            return DateTime.TryParseExact(date.ToString("yyyy-MM-dd"), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out tempDate);
        }
    }
}
