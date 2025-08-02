using FluentValidation;
using FluentValidation.Internal;
using FluentValidation.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SK_TECH.Shared.Validator
{
    public class AbstractValidatorTech<T> : AbstractValidator<T>
    {
        public Func<object, string, Task<IEnumerable<string>>> ValidateProperty => async (model, propertyName) =>
        {
            var context = new ValidationContext<T>((T)model, new PropertyChain(), new MemberNameValidatorSelector(new[] { propertyName }));

            ValidationResult result = await ValidateAsync(context);

            return result.IsValid
                ? Array.Empty<string>()
                : result.Errors.Select(e => e.ErrorMessage);
        };
    }
}
