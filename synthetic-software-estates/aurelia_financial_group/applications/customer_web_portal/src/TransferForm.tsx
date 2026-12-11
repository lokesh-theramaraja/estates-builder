import React, { FormEvent, useEffect, useMemo, useState } from "react";
import {
  AccountSummary,
  CurrencyCode,
  formatMinor,
  getDefaultTransferDraft,
  parseMajorToMinor,
  TransferDraft,
} from "./domain";
import { submitTransfer } from "./api";

type Props = {
  accessToken: string;
  customerId: string;
  accounts: AccountSummary[];
  preferredCurrency: CurrencyCode;
  onComplete: (paymentId: string) => void;
};

const REFERENCE_MAX_LENGTH = 80;

export function TransferForm({
  accessToken,
  customerId,
  accounts,
  preferredCurrency,
  onComplete,
}: Props) {
  const eligibleAccounts = useMemo(
    () => accounts.filter((account) => account.status === "OPEN"),
    [accounts],
  );
  const [draft, setDraft] = useState<TransferDraft>(() =>
    getDefaultTransferDraft(eligibleAccounts, preferredCurrency),
  );
  const [isSubmitting, setIsSubmitting] = useState(false);
  const [error, setError] = useState("");

  const source = eligibleAccounts.find((account) => account.accountId === draft.sourceAccountId);
  const destinations = eligibleAccounts.filter(
    (account) =>
      account.accountId !== draft.sourceAccountId &&
      (!source || account.currency === source.currency),
  );
  const amountMinor = parseMajorToMinor(draft.amountText, draft.currency);
  const amountError = transferAmountError(draft, source, amountMinor);

  useEffect(() => {
    if (!draft.sourceAccountId && eligibleAccounts.length > 0) {
      setDraft(getDefaultTransferDraft(eligibleAccounts, preferredCurrency));
    }
  }, [draft.sourceAccountId, eligibleAccounts, preferredCurrency]);

  function update<K extends keyof TransferDraft>(key: K, value: TransferDraft[K]) {
    setDraft((current) => ({ ...current, [key]: value }));
    setError("");
  }

  function changeSource(accountId: string) {
    const nextSource = eligibleAccounts.find((account) => account.accountId === accountId);
    const keepDestination = eligibleAccounts.some(
      (account) =>
        account.accountId === draft.destinationAccountId &&
        account.accountId !== accountId &&
        account.currency === nextSource?.currency,
    );
    setDraft((current) => ({
      ...current,
      sourceAccountId: accountId,
      currency: nextSource?.currency ?? current.currency,
      destinationAccountId: keepDestination
        ? current.destinationAccountId
        : eligibleAccounts.find(
            (account) => account.accountId !== accountId && account.currency === nextSource?.currency,
          )?.accountId ?? "",
    }));
    setError("");
  }

  async function handleSubmit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    if (!source || !amountMinor || amountError) {
      setError(amountError || "Select an eligible source account and destination account.");
      return;
    }
    if (!draft.destinationAccountId) {
      setError("Select a destination account.");
      return;
    }
    setIsSubmitting(true);
    setError("");
    try {
      const result = await submitTransfer(accessToken, crypto.randomUUID(), {
        customerId,
        sourceAccountId: draft.sourceAccountId,
        destinationAccountId: draft.destinationAccountId,
        amountMinor,
        currency: draft.currency,
        correlationId: crypto.randomUUID(),
        reference: draft.reference.trim() || undefined,
      });
      onComplete(result.paymentId);
    } catch (reason) {
      setError(reason instanceof Error ? reason.message : "Transfer could not be submitted.");
    } finally {
      setIsSubmitting(false);
    }
  }

  if (eligibleAccounts.length < 2) {
    return (
      <section aria-labelledby="transfer-heading">
        <h2 id="transfer-heading">Make a transfer</h2>
        <p>Two open accounts are required to make an account-to-account transfer.</p>
      </section>
    );
  }

  return (
    <form onSubmit={handleSubmit} aria-labelledby="transfer-heading" noValidate>
      <h2 id="transfer-heading">Transfer between your accounts</h2>
      <p>Transfers are reviewed for account status, available funds, and risk policy.</p>
      <label htmlFor="transfer-source">From account</label>
      <select
        id="transfer-source"
        value={draft.sourceAccountId}
        onChange={(event) => changeSource(event.currentTarget.value)}
        required
      >
        {eligibleAccounts.map((account) => (
          <option value={account.accountId} key={account.accountId}>
            {account.productName ?? "Deposit"} · {account.maskedNumber ?? account.accountId.slice(-8)}
          </option>
        ))}
      </select>

      <label htmlFor="transfer-destination">To account</label>
      <select
        id="transfer-destination"
        value={draft.destinationAccountId}
        onChange={(event) => update("destinationAccountId", event.currentTarget.value)}
        required
      >
        {destinations.map((account) => (
          <option value={account.accountId} key={account.accountId}>
            {account.productName ?? "Deposit"} · {account.maskedNumber ?? account.accountId.slice(-8)}
          </option>
        ))}
      </select>

      <label htmlFor="transfer-amount">Amount ({draft.currency})</label>
      <input
        id="transfer-amount"
        type="text"
        inputMode="decimal"
        autoComplete="off"
        value={draft.amountText}
        onChange={(event) => update("amountText", event.currentTarget.value)}
        aria-describedby="transfer-amount-help"
        aria-invalid={Boolean(draft.amountText && amountError)}
        required
      />
      <p id="transfer-amount-help">
        {source
          ? `Available balance: ${formatMinor(source.availableBalanceMinor, source.currency)}`
          : "Choose an open source account."}
      </p>
      {draft.amountText && amountError && <p role="alert">{amountError}</p>}

      <label htmlFor="transfer-reference">Reference (optional)</label>
      <input
        id="transfer-reference"
        type="text"
        maxLength={REFERENCE_MAX_LENGTH}
        value={draft.reference}
        onChange={(event) => update("reference", event.currentTarget.value)}
        autoComplete="off"
      />
      <p>{draft.reference.length}/{REFERENCE_MAX_LENGTH} characters</p>
      {draft.scheduledDate && (
        <p>Scheduled date: {new Date(draft.scheduledDate).toLocaleDateString()}</p>
      )}
      {error && <p role="alert">{error}</p>}
      <button type="submit" disabled={isSubmitting || Boolean(amountError)}>
        {isSubmitting ? "Submitting transfer…" : "Review and submit transfer"}
      </button>
      <p role="note">Submission is subject to account checks and bank processing rules.</p>
    </form>
  );
}

function transferAmountError(
  draft: TransferDraft,
  source: AccountSummary | undefined,
  amountMinor: number | undefined,
): string {
  if (!draft.amountText.trim()) return "Enter an amount.";
  if (amountMinor === undefined) {
    return "Enter a valid amount using no more decimal places than the currency supports.";
  }
  if (amountMinor <= 0) return "Amount must be greater than zero.";
  if (amountMinor > 10_000_000) return "Amount exceeds the sample transfer limit.";
  if (source && amountMinor > source.availableBalanceMinor) {
    return "Amount exceeds the source account's available balance.";
  }
  if (draft.sourceAccountId === draft.destinationAccountId) {
    return "Source and destination accounts must be different.";
  }
  return "";
}
