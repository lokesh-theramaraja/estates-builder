export type AccountSummary = {
  accountId: string;
  currency: string;
  availableBalanceMinor: number;
};

export async function loadAccounts(token: string, customerId: string): Promise<AccountSummary[]> {
  const response = await fetch(`/api/v1/accounts?customerId=${encodeURIComponent(customerId)}`, {
    headers: { Authorization: `Bearer ${token}`, Accept: "application/json" },
  });
  if (!response.ok) {
    throw new Error(`Account request failed (${response.status})`);
  }
  return response.json() as Promise<AccountSummary[]>;
}

export async function submitTransfer(
  token: string,
  idempotencyKey: string,
  request: {
    customerId: string;
    sourceAccountId: string;
    destinationAccountId: string;
    amountMinor: number;
    currency: string;
    correlationId: string;
  },
): Promise<{ paymentId: string; status: string }> {
  if (!/^[A-Za-z0-9._:-]{8,80}$/.test(idempotencyKey))
    throw new Error("Idempotency key must be 8-80 letters, digits, or . _ : -");
  if (!Number.isSafeInteger(request.amountMinor) || request.amountMinor <= 0)
    throw new Error("Transfer amount must be a positive integer in minor units");
  const response = await fetch("/api/v1/payments", {
    method: "POST",
    headers: {
      Authorization: `Bearer ${token}`,
      "Content-Type": "application/json",
      "Idempotency-Key": idempotencyKey,
    },
    body: JSON.stringify(request),
  });
  if (!response.ok) throw new Error(`Transfer request failed (${response.status})`);
  return response.json() as Promise<{ paymentId: string; status: string }>;
}
