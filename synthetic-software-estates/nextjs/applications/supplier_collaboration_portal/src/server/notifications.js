function required(value, label) {
  if (typeof value !== "string" || value.trim() === "") throw new Error(`${label}_REQUIRED`);
  return value.trim();
}

export function buildInvoiceCaseNotification(invoiceCase) {
  const caseId = required(invoiceCase.caseId, "CASE_ID");
  const supplierName = required(invoiceCase.supplierName, "SUPPLIER_NAME");
  const invoiceNumber = required(invoiceCase.invoiceNumber, "INVOICE_NUMBER");
  const variance = Number(invoiceCase.variance);
  if (!Number.isFinite(variance)) throw new Error("VARIANCE_INVALID");
  return {
    eventId: `invoice-case:${caseId}:v${invoiceCase.version}`,
    subject: `Action required for invoice ${invoiceNumber}`,
    body: `${supplierName}, please review the ${Math.abs(variance).toFixed(2)} ${invoiceCase.currency} receipt variance.`,
    caseId,
    recipient: required(invoiceCase.contactEmail, "SUPPLIER_EMAIL"),
  };
}

export function notificationIdempotencyKey(caseId, eventId) {
  return `${required(caseId, "CASE_ID")}:${required(eventId, "EVENT_ID")}`;
}
