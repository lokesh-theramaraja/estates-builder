import React, { useMemo, useState } from "react";
import { AccountSummary, CurrencyCode, formatMinor, isAccountSelectable } from "./domain";
import { AccountCard, AccountStatusLegend } from "./AccountCard";

type Props = {
  accounts: AccountSummary[];
  onSelect: (accountId: string) => void;
};

export function AccountPortfolio({ accounts, onSelect }: Props) {
  const [selectedId, setSelectedId] = useState("");
  const openCount = accounts.filter(isAccountSelectable).length;
  const currencyGroups = useMemo(() => groupBalancesByCurrency(accounts), [accounts]);

  function selectAccount(accountId: string) {
    setSelectedId(accountId);
    onSelect(accountId);
  }

  return (
    <section aria-labelledby="accounts-heading">
      <header className="section-heading">
        <div>
          <h2 id="accounts-heading">Your accounts</h2>
          <p>{openCount} open account{openCount === 1 ? "" : "s"}</p>
        </div>
      </header>
      <div className="account-grid">
        {accounts.map((account) => (
          <AccountCard
            account={account}
            selected={selectedId === account.accountId}
            onSelect={selectAccount}
            key={account.accountId}
          />
        ))}
      </div>
      {accounts.length === 0 && (
        <div className="empty-state">
          <h3>No accounts to show</h3>
          <p>If you expected to see an account, contact customer support.</p>
        </div>
      )}
      <section aria-labelledby="balances-heading">
        <h3 id="balances-heading">Balances by currency</h3>
        <p>Balances in different currencies are listed separately, not converted.</p>
        <ul>
          {currencyGroups.map(({ currency, totalMinor, accountCount }) => (
            <li key={currency}>
              {formatMinor(totalMinor, currency)} across {accountCount} account
              {accountCount === 1 ? "" : "s"}
            </li>
          ))}
        </ul>
      </section>
      <AccountStatusLegend />
    </section>
  );
}

type CurrencyBalance = {
  currency: CurrencyCode;
  totalMinor: number;
  accountCount: number;
};

export function groupBalancesByCurrency(accounts: AccountSummary[]): CurrencyBalance[] {
  const balances = new Map<CurrencyCode, CurrencyBalance>();
  for (const account of accounts) {
    const current = balances.get(account.currency) ?? {
      currency: account.currency,
      totalMinor: 0,
      accountCount: 0,
    };
    current.totalMinor += account.availableBalanceMinor;
    current.accountCount += 1;
    balances.set(account.currency, current);
  }
  return [...balances.values()].sort((left, right) =>
    left.currency.localeCompare(right.currency),
  );
}

export function accountCountLabel(accounts: AccountSummary[]): string {
  const count = accounts.length;
  return `${count} account${count === 1 ? "" : "s"}`;
}

export function totalAvailableBalance(
  accounts: AccountSummary[],
  currency: CurrencyCode,
): number {
  return accounts
    .filter((account) => account.currency === currency)
    .reduce((total, account) => total + account.availableBalanceMinor, 0);
}
