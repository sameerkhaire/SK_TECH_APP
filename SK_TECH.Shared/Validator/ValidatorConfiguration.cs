using FluentValidation;
using Microsoft.Extensions.Localization;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace SK_TECH.Shared.Validator
{
    public class ValidatorConfiguration<L>
    {
        private readonly IStringLocalizer<L> uiResourcesLocalizer;
        public ValidatorConfiguration(IStringLocalizer<L> uiResourcesLocalizer)
        {
            this.uiResourcesLocalizer = uiResourcesLocalizer;
        }
        public void Configure()
        {
            ValidatorOptions.Global.DisplayNameResolver = (type, memberInfo, expression) =>
            {
                if (memberInfo != null)
                {
                    var displayNameAttribute = memberInfo.GetCustomAttribute<DisplayNameAttribute>();
                    if (displayNameAttribute != null)
                    {
                        return uiResourcesLocalizer[displayNameAttribute.DisplayName];
                    }
                    return memberInfo.Name;
                }
                return null;
            };
        }
    }
}
