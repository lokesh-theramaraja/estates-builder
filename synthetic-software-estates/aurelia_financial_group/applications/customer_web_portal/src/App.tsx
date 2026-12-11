import React, { useEffect, useState } from "react";
import { AccountSummary, loadAccounts } from "./api";

type Props = { accessToken: string; customerId: string };

export function App({ accessToken, customerId }: Props) {
  const [accounts, setAccounts] = useState<AccountSummary[]>([]);
  const [error, setError] = useState("");

  useEffect(() => {
    let active = true;
    loadAccounts(accessToken, customerId)
      .then((result) => active && setAccounts(result))
      .catch((reason: Error) => active && setError(reason.message));
    return () => {
      active = false;
    };
  }, [accessToken, customerId]);

  return (
    <main>
      <h1>Aurelia online banking</h1>
      {error && <p role="alert">{error}</p>}
      <section aria-label="Deposit accounts">
        {accounts.map((account) => (
          <article key={account.accountId}>
            <h2>Account {account.accountId.slice(0, 8)}</h2>
            <p>
              Available balance: {formatMinorUnits(account.availableBalanceMinor, account.currency)}
            </p>
          </article>
        ))}
      </section>
      <nav aria-label="Banking services">
        <a href="/transfers">Make a transfer</a>
        <a href="/loans/apply">Apply for a loan</a>
      </nav>
    </main>
  );
}

function formatMinorUnits(amountMinor: number, currency: string): string {
  const formatter = new Intl.NumberFormat(undefined, { style: "currency", currency });
  const fractionDigits = formatter.resolvedOptions().maximumFractionDigits ?? 2;
  return formatter.format(amountMinor / 10 ** fractionDigits);
}
