<%@ WebHandler Language="C#" Class="WorkflowStatusHandler" %>
using System.Web;
public class WorkflowStatusHandler : IHttpHandler {
  public bool IsReusable => false;
  public void ProcessRequest(HttpContext context) {
    context.Response.ContentType = "application/json";
    context.Response.Write("{\"status\":\"review-required\"}");
  }
}
