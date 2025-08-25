using Bashkent_Api.Handlers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Http;

namespace Bashkent_Api
{
    public static class WebApiConfig
    {
        public static void Register(HttpConfiguration config)
        {
            // API key handler əlavə et
            config.MessageHandlers.Add(new ApiKeyHandler());

            // Web API configuration and services

            // Web API routes
            config.MapHttpAttributeRoutes();

            config.Routes.MapHttpRoute(
                name: "DefaultApi",
                routeTemplate: "api/{controller}/{id}",
                defaults: new { id = RouteParameter.Optional }
            );
        }
    }
}
