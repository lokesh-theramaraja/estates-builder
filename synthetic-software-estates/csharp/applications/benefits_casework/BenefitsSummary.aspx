<%@ Page Language="VB" MasterPageFile="~/Site.master" AutoEventWireup="true"
    CodeBehind="BenefitsSummary.aspx.vb" Inherits="Meridian.Benefits.Legacy.BenefitsSummaryPage" %>
<asp:Content ID="SummaryContent" ContentPlaceHolderID="MainContent" runat="server">
  <h1>Open enrollment summary</h1>
  <p>Current window: <asp:Label ID="EnrollmentWindow" runat="server" /></p>
  <p>Plan changes are reviewed by the HR Benefits team before they are applied.</p>
</asp:Content>
