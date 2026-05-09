using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Facebook;
using Microsoft.AspNetCore.Http;
using Newtonsoft.Json.Linq;
using Nop.Core;
using Nop.Core.Domain.Customers;
using Nop.Services.Authentication.External;
using Microsoft.AspNetCore.Mvc;


namespace Nop.Plugin.ExternalAuth.Facebook.Core
{
    public class FacebookProviderAuthorizer : IOAuthProviderFacebookAuthorizer
    {
        #region Fields

        private readonly IExternalAuthorizer _authorizer;
        private readonly ExternalAuthenticationSettings _externalAuthenticationSettings;
        private readonly FacebookExternalAuthSettings _facebookExternalAuthSettings;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IWebHelper _webHelper;

        #endregion

        #region Ctor

        public FacebookProviderAuthorizer(IExternalAuthorizer authorizer,
            ExternalAuthenticationSettings externalAuthenticationSettings,
            FacebookExternalAuthSettings facebookExternalAuthSettings,
            IHttpContextAccessor httpContextAccessor,
            IWebHelper webHelper)
        {
            this._authorizer = authorizer;
            this._externalAuthenticationSettings = externalAuthenticationSettings;
            this._facebookExternalAuthSettings = facebookExternalAuthSettings;
            this._httpContextAccessor = httpContextAccessor;
            this._webHelper = webHelper;
        }

        #endregion

        #region Utilities

        private string RequestEmailFromFacebook(string accessToken)
        {
            // TODO: Consider replacing with HttpClient (injected via IHttpClientFactory) for better performance
            var request = WebRequest.Create("https://graph.facebook.com/me?fields=email&access_token=" + EscapeUriDataStringRfc3986(accessToken));
            using (var response = request.GetResponse())
            {
                using (var responseStream = response.GetResponseStream())
                {
                    using (var reader = new StreamReader(responseStream))
                    {
                        var responseFromServer = reader.ReadToEnd();
                        var userInfo = JObject.Parse(responseFromServer);
                        if (userInfo["email"] != null)
                        {
                            return userInfo["email"].ToString();
                        }
                    }
                }
            }

            return string.Empty;
        }

        private AuthorizeState VerifyAuthentication(string returnUrl)
        {
            // TODO: Reimplement using ASP.NET Core authentication middleware.
            // In ASP.NET Core, Facebook authentication is handled via the authentication middleware pipeline.
            // The callback is processed by calling HttpContext.AuthenticateAsync(FacebookDefaults.AuthenticationScheme)
            // which returns an AuthenticateResult containing the user's claims principal.
            // Example:
            //   var authenticateResult = await _httpContextAccessor.HttpContext.AuthenticateAsync(FacebookDefaults.AuthenticationScheme);
            //   if (authenticateResult.Succeeded)
            //   {
            //       var externalIdentifier = authenticateResult.Principal.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            //       var email = authenticateResult.Principal.FindFirst(System.Security.Claims.ClaimTypes.Email)?.Value;
            //       var name = authenticateResult.Principal.FindFirst(System.Security.Claims.ClaimTypes.Name)?.Value;
            //       // Build parameters and authorize...
            //   }

            var httpContext = _httpContextAccessor.HttpContext;
            var authenticateResult = httpContext.AuthenticateAsync(FacebookDefaults.AuthenticationScheme).GetAwaiter().GetResult();

            if (authenticateResult.Succeeded)
            {
                var principal = authenticateResult.Principal;
                var externalIdentifier = principal.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
                var accessToken = authenticateResult.Properties?.GetTokenValue("access_token");

                if (string.IsNullOrEmpty(externalIdentifier))
                    throw new Exception("Authentication result does not contain id data");

                var parameters = new OAuthAuthenticationParameters(Provider.SystemName)
                {
                    ExternalIdentifier = externalIdentifier,
                    OAuthToken = accessToken ?? string.Empty,
                    OAuthAccessToken = externalIdentifier,
                };

                if (_externalAuthenticationSettings.AutoRegisterEnabled)
                    ParseClaims(principal, accessToken, parameters);

                var result = _authorizer.Authorize(parameters);

                return new AuthorizeState(returnUrl, result);
            }

            var state = new AuthorizeState(returnUrl, OpenAuthenticationStatus.Error);
            var error = authenticateResult.Failure?.Message ?? "Unknown error";
            state.AddError(error);
            return state;
        }

        private void ParseClaims(System.Security.Claims.ClaimsPrincipal principal, string accessToken, OAuthAuthenticationParameters parameters)
        {
            var claims = new UserClaims();
            claims.Contact = new ContactClaims();

            var email = principal.FindFirst(System.Security.Claims.ClaimTypes.Email)?.Value;
            if (!string.IsNullOrEmpty(email))
            {
                claims.Contact.Email = email;
            }
            else if (!string.IsNullOrEmpty(accessToken))
            {
                //request email from Facebook Graph API
                claims.Contact.Email = RequestEmailFromFacebook(accessToken);
            }

            claims.Name = new NameClaims();
            var name = principal.FindFirst(System.Security.Claims.ClaimTypes.Name)?.Value;
            if (!String.IsNullOrEmpty(name))
            {
                var nameSplit = name.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                if (nameSplit.Length >= 2)
                {
                    claims.Name.First = nameSplit[0];
                    claims.Name.Last = nameSplit[1];
                }
                else
                {
                    claims.Name.Last = nameSplit[0];
                }
            }

            parameters.AddClaim(claims);
        }

        private AuthorizeState RequestAuthentication()
        {
            var authUrl = GenerateServiceLoginUrl().AbsoluteUri;
            return new AuthorizeState("", OpenAuthenticationStatus.RequiresRedirect) { Result = new RedirectResult(authUrl) };
        }

        private Uri GenerateLocalCallbackUri()
        {
            string url = string.Format("{0}plugins/externalauthFacebook/logincallback/", _webHelper.GetStoreLocation());
            return new Uri(url);
        }

        private Uri GenerateServiceLoginUrl()
        {
            //code copied from DotNetOpenAuth.AspNet.Clients.FacebookClient file
            var builder = new UriBuilder("https://www.facebook.com/dialog/oauth");
            var args = new Dictionary<string, string>();
            args.Add("client_id", _facebookExternalAuthSettings.ClientKeyIdentifier);
            args.Add("redirect_uri", GenerateLocalCallbackUri().AbsoluteUri);
            args.Add("scope", "email");
            AppendQueryArgs(builder, args);
            return builder.Uri;
        }

        private void AppendQueryArgs(UriBuilder builder, IEnumerable<KeyValuePair<string, string>> args)
        {
            if (args != null && args.Any())
            {
                var builder2 = new StringBuilder();
                if (!string.IsNullOrEmpty(builder.Query))
                {
                    builder2.Append(builder.Query.Substring(1));
                    builder2.Append('&');
                }
                builder2.Append(CreateQueryString(args));
                builder.Query = builder2.ToString();
            }
        }
        private string CreateQueryString(IEnumerable<KeyValuePair<string, string>> args)
        {
            if (!args.Any())
            {
                return string.Empty;
            }
            var builder = new StringBuilder();
            foreach (KeyValuePair<string, string> pair in args)
            {
                builder.Append(EscapeUriDataStringRfc3986(pair.Key));
                builder.Append('=');
                builder.Append(EscapeUriDataStringRfc3986(pair.Value));
                builder.Append('&');
            }
            builder.Length--;
            return builder.ToString();
        }
        private readonly string[] UriRfc3986CharsToEscape = new string[] { "!", "*", "'", "(", ")" };
        private string EscapeUriDataStringRfc3986(string value)
        {
            var builder = new StringBuilder(Uri.EscapeDataString(value));
            for (int i = 0; i < UriRfc3986CharsToEscape.Length; i++)
            {
                builder.Replace(UriRfc3986CharsToEscape[i], Uri.HexEscape(UriRfc3986CharsToEscape[i][0]));
            }
            return builder.ToString();
        }

        #endregion

        #region Methods

        /// <summary>
        /// Authorize response
        /// </summary>
        /// <param name="returnUrl">Return URL</param>
        /// <param name="verifyResponse">true - Verify response;false - request authentication;null - determine automatically</param>
        /// <returns>Authorize state</returns>
        public AuthorizeState Authorize(string returnUrl, bool? verifyResponse = null)
        {
            if (!verifyResponse.HasValue)
                throw new ArgumentException("Facebook plugin cannot automatically determine verifyResponse property");

            if (verifyResponse.Value)
                return VerifyAuthentication(returnUrl);
            
            return RequestAuthentication();
        }

        #endregion
    }
}
