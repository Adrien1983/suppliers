using FluentValidation;
using Suppliers.API.Features.Users.Commands.RegisterUser;
using System.Globalization;

namespace Suppliers.API.Features.Settings.Commands.AddSetting
{
    public class CreateSettingCommandValidator : AbstractValidator<CreateSettingCommand>
    {
        public CreateSettingCommandValidator() 
        {
            //RuleFor(x => x.SatUuidValidationUrl).NotEmpty().When(x => x.SatUuidValidationUrl != null).WithMessage("SatUuidValidation url must not be empty.");
            RuleFor(x => x.SatUuidValidationUrl)
            //.NotNull().WithMessage("SatUuidValidation url must not be null.")
            //.NotEmpty().WithMessage("SatUuidValidation url must not be empty.")
            .Must(url => Uri.TryCreate(url, UriKind.Absolute, out _)).WithMessage("The field must be a valid URL.");
        }
    }
}
