using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net;
using System.Threading.Tasks;
using System.Threading;
using System.Web;
using System.Configuration;

namespace Bashkent_Api.Handlers
{
    public class ApiKeyHandler : DelegatingHandler
    {
        
        private const string ApiKeyHeader = "api_key";
        private static readonly string ExpectedApiKey = ConfigurationManager.AppSettings["ExpectedApiKey"]; // Web.config-dən də oxuya bilərsən

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            // Swagger və ya docs üçün icazə ver
            var path = request.RequestUri.AbsolutePath.ToLower();
            if (path.StartsWith("/swagger") || path.StartsWith("/swagger/docs"))
                return await base.SendAsync(request, cancellationToken);

            // API key yoxla
            if (!request.Headers.Contains(ApiKeyHeader) ||
                request.Headers.GetValues(ApiKeyHeader).FirstOrDefault() != ExpectedApiKey)
            {
                return request.CreateResponse(HttpStatusCode.Unauthorized, "API key is missing or invalid");
            }

            return await base.SendAsync(request, cancellationToken);
        }
    }
}