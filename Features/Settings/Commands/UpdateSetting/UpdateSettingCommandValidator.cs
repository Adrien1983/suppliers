using FluentValidation;
using Suppliers.API.Features.Users.Commands.RegisterUser;
using System;
using System.Globalization;
using System.Runtime;

namespace Suppliers.API.Features.Settings.Commands.UpdateSetting
{
    public class UpdateSettingCommandValidator : AbstractValidator<UpdateSettingCommand>
    {
        public UpdateSettingCommandValidator() 
        {
            //RuleFor(x => x.SatUuidValidationUrl).NotEmpty().When(x => x.SatUuidValidationUrl != null).WithMessage("SatUuidValidation url must not be empty.");
            
            RuleFor(x => x.SatUuidValidationUrl)
           //.NotNull().WithMessage("SatUuidValidation url must not be null.")
           //.NotEmpty().WithMessage("SatUuidValidation url must not be empty.")
           .Must(url => Uri.TryCreate(url, UriKind.Absolute, out _)).WithMessage("The field must be a valid URL.");

            RuleFor(x => x.SettingId).NotEmpty().WithMessage("SettingId is required.");
        }
    }
}
