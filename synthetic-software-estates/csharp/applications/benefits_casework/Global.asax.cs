using System;
using System.Diagnostics;
using System.Web;
using Meridian.Benefits.Services;

namespace Meridian.Benefits
{
    public sealed class Global : HttpApplication
    {
        protected void Application_Start(object sender, EventArgs e)
        {
            BenefitsCaseworkRuntime.Initialize();
        }

        protected void Application_BeginRequest(object sender, EventArgs e)
        {
            Context.Items["CorrelationId"] = Guid.NewGuid().ToString("N");
        }

        protected void Application_Error(object sender, EventArgs e)
        {
            var correlationId = Context.Items["CorrelationId"] as string ?? Guid.NewGuid().ToString("N");
            Trace.TraceError("Unhandled Benefits Casework error. CorrelationId={0}; Path={1}",
                correlationId, Request.Url.AbsolutePath);
            Context.Response.Headers["X-Correlation-ID"] = correlationId;
            Server.ClearError();
            Context.Response.StatusCode = 500;
            Context.Response.TrySkipIisCustomErrors = true;
            Context.Response.ContentType = "text/plain";
            Context.Response.Write("The benefits request could not be completed. Reference: " + correlationId);
        }
    }
}
