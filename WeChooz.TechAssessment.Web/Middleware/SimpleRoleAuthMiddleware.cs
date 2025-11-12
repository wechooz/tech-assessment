using System.Security.Claims;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;

namespace WeChooz.TechAssessment.Web.Middleware
{
    public class SimpleRoleAuthOptions : AuthenticationSchemeOptions
    {
    }

    public class SimpleRoleAuthHandler : AuthenticationHandler<SimpleRoleAuthOptions>
    {
        public SimpleRoleAuthHandler(
            IOptionsMonitor<SimpleRoleAuthOptions> options,
            ILoggerFactory logger,
            UrlEncoder encoder)
            : base(options, logger, encoder)
        {
        }

        protected override Task<AuthenticateResult> HandleAuthenticateAsync()
        {
            // Récupère le rôle à partir du cookie ou de l’en-tête HTTP
            string? role = null;

            if (Request.Cookies.TryGetValue("user-role", out var cookieRole))
                role = cookieRole;
            else if (Request.Headers.TryGetValue("X-User-Role", out var headerRole))
                role = headerRole.ToString();

            if (string.IsNullOrEmpty(role))
                return Task.FromResult(AuthenticateResult.NoResult());

            if (role != "formation" && role != "sales")
                return Task.FromResult(AuthenticateResult.Fail("Invalid role"));

            // Crée un ClaimsPrincipal avec le rôle
            var claims = new[]
            {
                new Claim(ClaimTypes.Name, role),
                new Claim(ClaimTypes.Role, role)
            };
            var identity = new ClaimsIdentity(claims, Scheme.Name);
            var principal = new ClaimsPrincipal(identity);
            var ticket = new AuthenticationTicket(principal, Scheme.Name);

            return Task.FromResult(AuthenticateResult.Success(ticket));
        }
    }
}
