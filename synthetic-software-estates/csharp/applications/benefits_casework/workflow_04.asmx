<%@ WebService Language="C#" Class="WorkflowService" %>
using System.Web.Services;
[WebService(Namespace = "urn:meridian:workflow")]
public class WorkflowService : WebService {
  [WebMethod]
  public string ValidateReference(string reference) =>
    string.IsNullOrWhiteSpace(reference) ? "REFERENCE_REQUIRED" : "REVIEW";
}
