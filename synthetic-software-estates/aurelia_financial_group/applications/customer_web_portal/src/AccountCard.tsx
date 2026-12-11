import React from "react";
import { AccountSummary, formatMinor, maskAccountNumber } from "./domain";

type Props = {
  account: AccountSummary;
  selected: boolean;
  onSelect: (accountId: string) => void;
};

export function AccountCard({ account, selected, onSelect }: Props) {
  const isOpen = account.status === "OPEN";
  const accountLabel = account.maskedNumber
    ? maskAccountNumber(account.maskedNumber)
    : `•••• ${account.accountId.slice(-4)}`;

  return (
    <article
      className={`account-card${selected ? " account-card--selected" : ""}`}
      aria-labelledby={`account-${account.accountId}`}
    >
      <header>
        <div>
          <p>{account.productName ?? "Deposit account"}</p>
          <h3 id={`account-${account.accountId}`}>{accountLabel}</h3>
        </div>
        <span className={`account-status account-status--${account.status.toLowerCase()}`}>
          {account.status.toLowerCase()}
        </span>
      </header>
      <dl>
        <div>
          <dt>Available balance</dt>
          <dd>{formatMinor(account.availableBalanceMinor, account.currency)}</dd>
        </div>
        {account.openedAt && (
          <div>
            <dt>Opened</dt>
            <dd>{new Date(account.openedAt).toLocaleDateString()}</dd>
          </div>
        )}
      </dl>
      <button
        type="button"
        onClick={() => onSelect(account.accountId)}
        aria-pressed={selected}
        disabled={!isOpen}
      >
        {selected ? "Selected account" : "View account"}
      </button>
      {!isOpen && <p>This account is not available for new transfers.</p>}
    </article>
  );
}

export function AccountCardSkeleton() {
  return (
    <article className="account-card account-card--loading" aria-busy="true">
      <span className="visually-hidden">Loading account summary</span>
      <div className="skeleton skeleton--title" />
      <div className="skeleton skeleton--balance" />
      <div className="skeleton skeleton--action" />
    </article>
  );
}

export function AccountStatusLegend() {
  return (
    <details>
      <summary>What account statuses mean</summary>
      <dl>
        <dt>Open</dt>
        <dd>Available for eligible banking activity.</dd>
        <dt>Frozen</dt>
        <dd>Temporarily restricted; contact the bank for assistance.</dd>
        <dt>Closed</dt>
        <dd>No new activity can be initiated.</dd>
      </dl>
    </details>
  );
}

export function accountAvailabilityMessage(account: AccountSummary): string {
  switch (account.status) {
    case "OPEN":
      return "Available for eligible transfers.";
    case "FROZEN":
      return "This account is temporarily restricted.";
    case "CLOSED":
      return "This account is closed.";
  }
}
