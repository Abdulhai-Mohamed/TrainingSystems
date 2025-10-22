using Hangfire.Dashboard;
using Microsoft.AspNetCore.Http;
using System.IdentityModel.Tokens.Jwt;

namespace Services.Hangfire_Service
{
    public class HangfireDashboardJwtAuthorizationFilter : IDashboardAuthorizationFilter
    {
        public HangfireDashboardJwtAuthorizationFilter()
        { }

        public bool Authorize(DashboardContext context)
        {
            HttpContext httpContext = context.GetHttpContext();
            string jwtToken = httpContext.Request.Cookies["AccessTokenCookie"];//"eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJodHRwOi8vc2NoZW1hcy54bWxzb2FwLm9yZy93cy8yMDA1LzA1L2lkZW50aXR5L2NsYWltcy9uYW1lIjoiYWJkbyIsImV4cCI6MTcwMjUyNTE3MiwiaXNzIjoiVHJhaW5pbmdTeXN0ZW1BcGkiLCJhdWQiOiJodHRwczovL2xvY2FsaG9zdDo3MTMxIn0.cmN0VLoi9W7R_FDJMBI50ibTWFFmWQPJ5qjDLSkVk6o"

            if (String.IsNullOrEmpty(jwtToken))
            {
                return false;
            }

            var handler = new JwtSecurityTokenHandler();
            var jwtSecurityToken = handler.ReadJwtToken(jwtToken);//{{"alg":"HS256","typ":"JWT"}.{"http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name":"abdo","exp":1702525172,"iss":"TrainingSystemApi","aud":"https://localhost:7131"}}
            try
            {
                // Only authenticated users who have the required claims  can access the dashboard.
                return jwtSecurityToken.Claims.Any(t => t.Type == "http://schemas.microsoft.com/ws/2008/06/identity/claims/role" && t.Value == "SuperAdmin");
                //return jwtSecurityToken != null ? true : false;
            }
            catch (Exception exception)
            {
                throw exception;
            }
        }
    }
}