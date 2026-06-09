using FluentValidation;
using Suppliers.API.Features.Users.Commands.RegisterUser;
using System;
using System.Globalization;
using System.Runtime;

namespace Suppliers.API.Features.AcumaticaSettings.Commands.UpdateAcumaticaSetting
{
    public class UpdatetAcumaticaSettingCommandValidator : AbstractValidator<UpdateAcumaticaSettingCommand>
    {
        public UpdatetAcumaticaSettingCommandValidator() 
        {
            RuleFor(x => x.AcumaticaBaseUrl).NotEmpty().When(x => x.AcumaticaBaseUrl != null).WithMessage("Base url must not be empty.");
            RuleFor(x => x.AcumaticaLoginEndpoint).NotEmpty().When(x => x.AcumaticaLoginEndpoint != null).WithMessage("Login endpoint must not be empty.");
            RuleFor(x => x.AcumaticaLoginName).NotEmpty().When(x => x.AcumaticaLoginName != null).WithMessage("Login name must not be empty.");
            RuleFor(x => x.AcumaticaLoginPassword).NotEmpty().When(x => x.AcumaticaLoginPassword != null).WithMessage("Login password must not be empty.");
            RuleFor(x => x.AcumaticaVendorEndpoint).NotEmpty().When(x => x.AcumaticaVendorEndpoint != null).WithMessage("Vendor endpoint must not be empty.");
            RuleFor(x => x.AcumaticaPurchaseOrderEndpoint).NotEmpty().When(x => x.AcumaticaPurchaseOrderEndpoint != null).WithMessage("Purchase order endpoint must not be empty.");
            RuleFor(x => x.AcumaticaBillEndpoint).NotEmpty().When(x => x.AcumaticaBillEndpoint != null).WithMessage("Bill endpoint must not be empty.");
            RuleFor(x => x.AcumaticaCheckEndpoint).NotEmpty().When(x => x.AcumaticaCheckEndpoint != null).WithMessage("Check endpoint must not be empty.");
            RuleFor(x => x.AcumaticaReceptionEndpoint).NotEmpty().When(x => x.AcumaticaReceptionEndpoint != null).WithMessage("Reception endpoint must not be empty.");

            RuleFor(x => x.SyncFrequencyMinutes).GreaterThan(0).WithMessage("Sync frequency minutes must be greater than zero.");
            
            RuleFor(x => x.OwnerUserId).NotEmpty().WithMessage("OwnerUserId is required.");
        }
    }
}
