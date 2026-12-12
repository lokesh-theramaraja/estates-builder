<%@ page contentType="text/html; charset=UTF-8" pageEncoding="UTF-8" %>
<%@ taglib prefix="meridian" uri="http://meridian.example/tags/ui" %>
<%@ taglib prefix="s" uri="/struts-tags" %>
<!doctype html>
<html lang="en">
<head>
  <meta charset="UTF-8">
  <meta name="viewport" content="width=device-width, initial-scale=1">
  <title>Loan application intake</title>
</head>
<body>
  <main>
    <h1>Loan application intake</h1>
    <form id="loan-application" action="${pageContext.request.contextPath}/api/loan-applications.action" method="post">
      <meridian:textField name="customerId" label="%{getText('loan.customerId')}"/>
      <meridian:textField name="amount" label="%{getText('loan.amount')}" type="number"/>
      <meridian:textField name="termMonths" label="%{getText('loan.termMonths')}" type="number"/>
      <button type="submit"><s:text name="loan.submit"/></button>
    </form>
    <jsp:include page="/WEB-INF/views/loan-result.jspx"/>
  </main>
  <script>
    const form = document.getElementById("loan-application");
    const result = document.getElementById("loan-result");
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
        ? `Loan application ${payload.id} created with status ${payload.status}.`
        : payload.error || "Loan application could not be created.";
    });
  </script>
</body>
</html>
