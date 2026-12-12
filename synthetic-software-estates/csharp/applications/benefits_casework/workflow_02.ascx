<%@ Control Language="C#" CodeBehind="workflow_02.ascx.cs" Inherits="Meridian.Benefits.BenefitPlanSelector" %>
<div class="field">
  <asp:Label ID="PlanCodeLabel" runat="server" AssociatedControlID="PlanCodeList"
             Text="<%$ Resources:Benefits, PlanCodeLabel %>" />
  <asp:DropDownList ID="PlanCodeList" runat="server">
    <asp:ListItem Value="" Text="Select a benefit plan" />
    <asp:ListItem Value="MEDICAL_STANDARD" Text="Medical - Standard" />
    <asp:ListItem Value="MEDICAL_PLUS" Text="Medical - Plus" />
    <asp:ListItem Value="DENTAL_BASIC" Text="Dental - Basic" />
    <asp:ListItem Value="VISION" Text="Vision" />
  </asp:DropDownList>
  <asp:RequiredFieldValidator ID="PlanCodeRequired" runat="server"
      ControlToValidate="PlanCodeList" InitialValue="" ErrorMessage="Choose a plan."
      Display="Dynamic" />
</div>
