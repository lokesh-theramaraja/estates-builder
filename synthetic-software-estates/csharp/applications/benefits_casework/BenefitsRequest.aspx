<%@ Page Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true"
    CodeBehind="BenefitsRequest.aspx.cs" Inherits="Meridian.Benefits.BenefitsRequestPage" %>
<%@ Register Src="~/workflow_02.ascx" TagPrefix="benefits" TagName="BenefitPlanSelector" %>
<asp:Content ID="RequestContent" ContentPlaceHolderID="MainContent" runat="server">
  <h1>Employee benefit change</h1>
  <p>Submit an eligible plan change for the open-enrollment window.</p>
  <asp:ValidationSummary ID="RequestValidation" runat="server" CssClass="validation-summary" />
  <asp:Label ID="EmployeeIdLabel" runat="server" AssociatedControlID="EmployeeIdInput"
             Text="<%$ Resources:Benefits, EmployeeIdLabel %>" />
  <asp:TextBox ID="EmployeeIdInput" runat="server" MaxLength="24" ClientIDMode="Static" />
  <asp:RequiredFieldValidator ID="EmployeeIdRequired" runat="server"
      ControlToValidate="EmployeeIdInput" ErrorMessage="Employee identifier is required."
      Display="Dynamic" />
  <benefits:BenefitPlanSelector ID="PlanSelector" runat="server" />
  <asp:Label ID="EffectiveDateLabel" runat="server" AssociatedControlID="EffectiveDateInput"
             Text="<%$ Resources:Benefits, EffectiveDateLabel %>" />
  <asp:TextBox ID="EffectiveDateInput" runat="server" TextMode="Date" ClientIDMode="Static" />
  <asp:RequiredFieldValidator ID="EffectiveDateRequired" runat="server"
      ControlToValidate="EffectiveDateInput" ErrorMessage="Choose an effective date."
      Display="Dynamic" />
  <asp:Button ID="SubmitRequest" runat="server" Text="Submit for review" ClientIDMode="Static"
      OnClick="SubmitRequest_Click" CssClass="primary-action" />
  <asp:Label ID="DecisionMessage" runat="server" CssClass="decision-message"
      role="status" EnableViewState="false" />
  <script src="Scripts/benefits-request.js"></script>
</asp:Content>
