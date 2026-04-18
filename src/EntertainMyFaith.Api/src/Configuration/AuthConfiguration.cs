using Api.Auth;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

namespace Api.Configuration;

internal static class AuthConfiguration
{
    internal static string? GetAuthority(this IConfiguration configuration)
    {
        var authBaseUrl = configuration.GetConnectionString("auth") 
                          ?? configuration.GetValue<string>("AUTH_HTTPS")
                          ?? configuration.GetValue<string>("AUTH_HTTP");

        var realm = configuration.GetValue<string>("Identity:Realm") ?? "master";
        return authBaseUrl is null ? null : $"{authBaseUrl.TrimEnd('/')}/realms/{realm}";
    }


    extension(IHostApplicationBuilder builder)
    {
        internal IHostApplicationBuilder IncludeAuthentication()
        {
            var authority = builder.Configuration.GetAuthority();
            var clientId = builder.Configuration.GetValue<string>("Identity:ClientId");

            builder.Services.AddScoped<IUserIdentityContext, UserIdentityContext>();

            builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                   .AddJwtBearer(options =>
                   {
                       options.Authority = authority;
                       options.Audience = clientId;
                       options.TokenValidationParameters = new TokenValidationParameters
                       {
                           ValidateIssuerSigningKey = true,
                           ValidateIssuer = true,
                           ValidateAudience = true,
                           ValidIssuer = authority,
                           ValidAudience = clientId,
                       };
                       
                       // For debugging 401 issues
                       options.Events = new JwtBearerEvents
                       {
                           OnAuthenticationFailed = context =>
                           {
                               Console.WriteLine($"Auth failed: {context.Exception.Message}");
                               return Task.CompletedTask;
                           },
                           OnForbidden = context =>
                           {
                               Console.WriteLine("Forbidden");
                               return Task.CompletedTask;
                           }
                       };

                   });

            builder.Services.AddAuthorization();

            return builder;
        }
    }
}
