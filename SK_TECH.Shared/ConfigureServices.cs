using Microsoft.Extensions.DependencyInjection;
using SK_TECH.Shared.Validator;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SK_TECH.Shared
{
    public static class ConfigureServices
    {
        public static IServiceCollection AddSKTECHSharedServices(this IServiceCollection services)
        {
            services.AddTransient<ValidatorConfiguration<UIResources>>();
            services.AddTransient<UserValidator>();
            return services;
        }
    }
}
