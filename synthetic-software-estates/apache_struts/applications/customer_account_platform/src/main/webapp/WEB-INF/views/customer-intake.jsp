<%@ page contentType="text/html; charset=UTF-8" pageEncoding="UTF-8" %>
<%@ taglib prefix="meridian" uri="http://meridian.example/tags/ui" %>
<%@ taglib prefix="s" uri="/struts-tags" %>
<!doctype html>
<html lang="en">
<head>
  <meta charset="UTF-8">
  <meta name="viewport" content="width=device-width, initial-scale=1">
  <title>Customer registration</title>
</head>
<body>
  <main>
    <h1>Customer registration</h1>
    <form id="customer-registration" action="${pageContext.request.contextPath}/api/customers.action" method="post">
      <meridian:textField name="fullName" label="%{getText('customer.fullName')}"/>
      <meridian:textField name="email" label="%{getText('customer.email')}" type="email"/>
      <button type="submit"><s:text name="customer.register"/></button>
    </form>
    <jsp:include page="/WEB-INF/views/customer-result.jspx"/>
  </main>
  <script>
    const form = document.getElementById("customer-registration");
    const result = document.getElementById("customer-result");
    form.addEventListener("submit", async (event) => {
      event.preventDefault();
      const body = new URLSearchParams(new FormData(form));
      const response = await fetch(form.action, {
        method: "POST",
        headers: { "Content-Type": "application/x-www-form-urlencoded" },
        body
      });
      const payload = await response.json();
      result.textContent = response.ok && !payload.error
        ? `Customer ${payload.id} registered with status ${payload.status}.`
        : payload.error || "Customer registration could not be completed.";
    });
  </script>
</body>
</html>
