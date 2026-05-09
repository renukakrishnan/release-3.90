//Contributor:  Nicholas Mayne

using System.Collections.Generic;
using Microsoft.AspNetCore.Http;
using Nop.Core.Infrastructure;
using Newtonsoft.Json;

namespace Nop.Services.Authentication.External
{
    /// <summary>
    /// External authorizer helper
    /// </summary>
    public static partial class ExternalAuthorizerHelper
    {
        private const string ParametersKey = "nop.externalauth.parameters";
        private const string ErrorsKey = "nop.externalauth.errors";

        private static ISession GetSession()
        {
            var httpContextAccessor = EngineContext.Current.Resolve<IHttpContextAccessor>();
            return httpContextAccessor.HttpContext?.Session;
        }

        public static void StoreParametersForRoundTrip(OpenAuthenticationParameters parameters)
        {
            var session = GetSession();
            if (session != null)
            {
                var json = JsonConvert.SerializeObject(parameters);
                session.SetString(ParametersKey, json);
            }
        }

        public static OpenAuthenticationParameters RetrieveParametersFromRoundTrip(bool removeOnRetrieval)
        {
            var session = GetSession();
            if (session == null)
                return null;

            var json = session.GetString(ParametersKey);
            if (json == null)
                return null;

            if (removeOnRetrieval)
                RemoveParameters();

            return JsonConvert.DeserializeObject<OpenAuthenticationParameters>(json);
        }

        public static void RemoveParameters()
        {
            var session = GetSession();
            session?.Remove(ParametersKey);
        }

        public static void AddErrorsToDisplay(string error)
        {
            var session = GetSession();
            if (session == null)
                return;

            var json = session.GetString(ErrorsKey);
            var errors = json != null 
                ? JsonConvert.DeserializeObject<List<string>>(json) 
                : new List<string>();
            
            errors.Add(error);
            session.SetString(ErrorsKey, JsonConvert.SerializeObject(errors));
        }

        public static IList<string> RetrieveErrorsToDisplay(bool removeOnRetrieval)
        {
            var session = GetSession();
            if (session == null)
                return null;

            var json = session.GetString(ErrorsKey);
            if (json == null)
                return null;

            var errors = JsonConvert.DeserializeObject<List<string>>(json);
            
            if (removeOnRetrieval)
                session.Remove(ErrorsKey);

            return errors;
        }
    }
}
