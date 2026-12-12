(function () {
  "use strict";

  var employee = document.getElementById("EmployeeIdInput");
  var effectiveDate = document.getElementById("EffectiveDateInput");
  var submit = document.getElementById("SubmitRequest");
  if (!employee || !effectiveDate || !submit) return;

  submit.addEventListener("click", function (event) {
    var employeeId = employee.value.trim();
    if (employeeId.length < 4 || employeeId.length > 24) {
      employee.setCustomValidity("Enter the employee identifier from the HR directory.");
      event.preventDefault();
      employee.reportValidity();
      return;
    }

    employee.setCustomValidity("");
    if (!effectiveDate.value) {
      effectiveDate.setCustomValidity("Choose an effective date.");
      event.preventDefault();
      effectiveDate.reportValidity();
      return;
    }
    effectiveDate.setCustomValidity("");
  });
}());
