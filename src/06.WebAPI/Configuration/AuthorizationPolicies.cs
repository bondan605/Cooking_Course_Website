using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.DependencyInjection;

namespace MyApp.WebAPI.Configuration
{
    public static class AuthorizationPolicies
    {
        public static IServiceCollection AddAuthorizationPolicies(this IServiceCollection services)
        {
            services.AddAuthorization(options =>
            {
                // Role USER hanya untuk pengguna biasa
                options.AddPolicy("RequireUserRole", policy =>
                    policy.RequireRole("USER"));

                // Role ADMIN untuk akses penuh
                options.AddPolicy("RequireAdminRole", policy =>
                    policy.RequireRole("ADMIN"));
            });

            return services;
        }
    }
}
