<%@ Application Language="C#" %>
<script runat="server">
  void Application_Error(object sender, EventArgs e) {
    // Record a correlation ID; do not expose exception details to the browser.
  }
</script>
