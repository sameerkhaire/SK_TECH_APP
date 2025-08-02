using FluentValidation;
using Microsoft.Extensions.Localization;
using SK_TECH.Shared.Resourcesss;
using SK_TECH.Shared_Utilies.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SK_TECH.Shared.Validator
{
    public class UserValidator:AbstractValidatorTech<UserModel>
    {
        public UserValidator(IStringLocalizer<Messages> messagesLocalizer, IStringLocalizer<UIResources> uiResourcesLocalizer)
        {
            RuleFor(x => x.Email).NotEmpty().WithMessage("Email is required");
            RuleFor(x => x.Name).NotEmpty().WithMessage("Name is required");

        }
    }
}
