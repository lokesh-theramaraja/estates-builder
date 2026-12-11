import {
  CurrencyCode,
  LoanPurpose,
} from "./domain";

export type AccountSummary = import("./domain").AccountSummary;
export type LoanSubmission = {
  loanApplicationId: string;
  status: string;
};

export class PortalApiError extends Error {
  constructor(
    message: string,
    readonly status: number,
    readonly code?: string,
  ) {
    super(message);
    this.name = "PortalApiError";
  }
}

async function requestJson<T>(
  path: string,
  token: string,
  init: RequestInit = {},
): Promise<T> {
  const response = await fetch(path, {
    ...init,
    headers: {
      Accept: "application/json",
      Authorization: `Bearer ${token}`,
      ...init.headers,
    },
  });
  if (!response.ok) {
    let message = `Request failed (${response.status})`;
    let code: string | undefined;
    try {
      const body = await response.json() as { detail?: unknown; error?: unknown; code?: unknown };
      if (typeof body.detail === "string") message = body.detail;
      else if (typeof body.error === "string") message = body.error;
      if (typeof body.code === "string") code = body.code;
    } catch (error) {
      if (!(error instanceof SyntaxError)) throw error;
    }
    throw new PortalApiError(message, response.status, code);
  }
  if (response.status === 204) return undefined as T;
  return response.json() as Promise<T>;
}

export async function loadAccounts(token: string, customerId: string): Promise<AccountSummary[]> {
  if (!customerId) throw new Error("Customer identifier is required");
  return requestJson(
    `/api/v1/accounts?customerId=${encodeURIComponent(customerId)}`,
    token,
  );
}

export async function submitTransfer(
  token: string,
  idempotencyKey: string,
  request: {
    customerId: string;
    sourceAccountId: string;
    destinationAccountId: string;
    amountMinor: number;
    currency: CurrencyCode;
    correlationId: string;
    reference?: string;
  },
): Promise<{ paymentId: string; status: string }> {
  if (!/^[A-Za-z0-9._:-]{8,80}$/.test(idempotencyKey))
    throw new Error("Idempotency key must be 8-80 letters, digits, or . _ : -");
  if (!Number.isSafeInteger(request.amountMinor) || request.amountMinor <= 0)
    throw new Error("Transfer amount must be a positive integer in minor units");
  if (!request.customerId || !request.sourceAccountId || !request.destinationAccountId) {
    throw new Error("Customer and both account identifiers are required");
  }
  if (request.sourceAccountId === request.destinationAccountId) {
    throw new Error("Choose two different accounts");
  }
  if (!/^[A-Za-z0-9._:-]{8,80}$/.test(request.correlationId)) {
    throw new Error("Correlation identifier must be 8-80 letters, digits, or . _ : -");
  }
  return requestJson("/api/v1/payments", token, {
    method: "POST",
    headers: {
      "Content-Type": "application/json",
      "Idempotency-Key": idempotencyKey,
    },
    body: JSON.stringify(request),
  });
}

export async function submitLoanApplication(
  token: string,
  idempotencyKey: string,
  request: {
    customerId: string;
    requestedAmountMinor: number;
    currency: CurrencyCode;
    termMonths: number;
    correlationId: string;
    purpose: LoanPurpose;
    annualIncomeMinor: number;
    employmentStatus: string;
    consentToCreditCheck: true;
  },
): Promise<LoanSubmission> {
  if (!/^[A-Za-z0-9._:-]{8,80}$/.test(idempotencyKey)) {
    throw new Error("Idempotency key must be 8-80 letters, digits, or . _ : -");
  }
  if (!Number.isSafeInteger(request.requestedAmountMinor) || request.requestedAmountMinor < 100_000) {
    throw new Error("Loan amount is below the supported minimum");
  }
  if (!Number.isSafeInteger(request.annualIncomeMinor) || request.annualIncomeMinor <= 0) {
    throw new Error("Annual income must be a positive amount");
  }
  if (!request.consentToCreditCheck) {
    throw new Error("Credit-check consent is required");
  }
  return requestJson("/api/v1/loan-applications", token, {
    method: "POST",
    headers: {
      "Content-Type": "application/json",
      "Idempotency-Key": idempotencyKey,
    },
    body: JSON.stringify(request),
  });
}
