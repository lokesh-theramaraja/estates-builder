using System;
using System.Web;
using System.Web.Script.Serialization;
using Meridian.Benefits.Services;

namespace Meridian.Benefits
{
    public sealed class BenefitStatusHandler : IHttpHandler
    {
        public bool IsReusable { get { return true; } }

        public void ProcessRequest(HttpContext context)
        {
            context.Response.ContentType = "application/json";
            context.Response.Headers["Cache-Control"] = "no-store";
            var reference = (context.Request.QueryString["reference"] ?? String.Empty).Trim();
            var request = BenefitsCaseworkRuntime.Service.Find(reference);
            if (request == null)
            {
                context.Response.StatusCode = 404;
                context.Response.Write(new JavaScriptSerializer().Serialize(new { error = "BENEFIT_REQUEST_NOT_FOUND" }));
                return;
            }

            context.Response.Write(new JavaScriptSerializer().Serialize(new
            {
                request.Reference,
                request.Status,
                request.Version,
                request.EffectiveDate
            }));
        }
    }
}
