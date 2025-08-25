using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Configuration;
using Bashkent_Api.Models;

namespace Bashkent_Api.Controllers
{
    public class ValuesController : ApiController
    {
        /*DataTable dt = new DataTable();

        SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["DBconn"].ConnectionString);*/
        

        [HttpPost]
        [Route("Sifarish/SifarishPOST/")]
        public HttpResponseMessage SifarishPOST([FromBody] SalesInvoicesModel sifarish)
        {
            if (sifarish == null)
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, "Data cannot be empty.");
            }

            var response = LogoProsesleri.LogoyaAtma(sifarish);

            return Request.CreateResponse(HttpStatusCode.OK, response);
        }

        [HttpPost]
        [Route("Sifarish/IstehsalPOST/")]
        public HttpResponseMessage IstehsalPOST([FromBody] IstehsalPostModel istehsalPostModel)
        {
            if (istehsalPostModel == null)
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, "Data cannot be empty.");
            }

            var response = LogoProsesleri.LogoyaIstahsalAtma(istehsalPostModel.anbarkodu, istehsalPostModel.miqdar, istehsalPostModel.itemcode);

            return Request.CreateResponse(HttpStatusCode.OK, response);
        }
    }
}
