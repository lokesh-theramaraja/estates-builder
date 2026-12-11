export type InvoiceState = "OPEN" | "UNDER_REVIEW" | "RESOLVED" | "WITHDRAWN";

export type InvoiceCase = {
  caseId: string;
  supplierId: string;
  invoiceNumber: string;
  invoiceAmount: number;
  receiptAmount: number;
  currency: string;
  state: InvoiceState;
  owner: string;
  version: number;
};

export type InvoiceDecision = {
  caseId: string;
  state: InvoiceState;
  reason: string;
  expectedVersion: number;
};

export function invoiceVariance(caseRecord: InvoiceCase): number {
  return Math.round((caseRecord.invoiceAmount - caseRecord.receiptAmount) * 100) / 100;
}

export function validateInvoiceCase(caseRecord: InvoiceCase): string[] {
  const errors: string[] = [];
  if (!caseRecord.caseId.trim()) errors.push("CASE_ID_REQUIRED");
  if (!caseRecord.supplierId.trim()) errors.push("SUPPLIER_REQUIRED");
  if (!caseRecord.invoiceNumber.trim()) errors.push("INVOICE_NUMBER_REQUIRED");
  if (!Number.isFinite(caseRecord.invoiceAmount) || caseRecord.invoiceAmount < 0) errors.push("INVOICE_AMOUNT_INVALID");
  if (!Number.isFinite(caseRecord.receiptAmount) || caseRecord.receiptAmount < 0) errors.push("RECEIPT_AMOUNT_INVALID");
  if (!/^[A-Z]{3}$/.test(caseRecord.currency)) errors.push("CURRENCY_INVALID");
  if (!Number.isInteger(caseRecord.version) || caseRecord.version < 1) errors.push("VERSION_INVALID");
  return errors;
}

export function assessInvoiceCase(caseRecord: InvoiceCase, tolerance: number): InvoiceDecision {
  const errors = validateInvoiceCase(caseRecord);
  if (errors.length) return { caseId: caseRecord.caseId, state: "UNDER_REVIEW", reason: errors[0], expectedVersion: caseRecord.version };
  if (!Number.isFinite(tolerance) || tolerance < 0) throw new Error("TOLERANCE_INVALID");
  const variance = Math.abs(invoiceVariance(caseRecord));
  if (variance > tolerance) {
    return { caseId: caseRecord.caseId, state: "UNDER_REVIEW", reason: "RECEIPT_VARIANCE", expectedVersion: caseRecord.version };
  }
  return { caseId: caseRecord.caseId, state: "RESOLVED", reason: "MATCH_WITHIN_TOLERANCE", expectedVersion: caseRecord.version };
}

export function applyInvoiceDecision(caseRecord: InvoiceCase, decision: InvoiceDecision, expectedVersion: number): InvoiceCase {
  if (caseRecord.caseId !== decision.caseId) throw new Error("CASE_DECISION_MISMATCH");
  if (caseRecord.version !== expectedVersion || decision.expectedVersion !== expectedVersion) throw new Error("CASE_VERSION_CONFLICT");
  if (caseRecord.state === "RESOLVED" || caseRecord.state === "WITHDRAWN") throw new Error("CASE_ALREADY_CLOSED");
  return { ...caseRecord, state: decision.state, version: caseRecord.version + 1 };
}
