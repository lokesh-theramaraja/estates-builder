import React, { useCallback, useEffect, useMemo, useState } from "react";
import { loadAccounts } from "./api";
import { AccountSummary, CurrencyCode, PageNotice } from "./domain";
import { AccountCardSkeleton } from "./AccountCard";
import { AccountPortfolio } from "./AccountPortfolio";
import { LoanApplicationForm } from "./LoanApplicationForm";
import { TransferForm } from "./TransferForm";

type Props = {
  accessToken: string;
  customerId: string;
};

type PortalPage = "overview" | "transfer" | "loan" | "support";

const NAVIGATION: Array<{ page: PortalPage; label: string }> = [
  { page: "overview", label: "Overview" },
  { page: "transfer", label: "Transfer" },
  { page: "loan", label: "Loans" },
  { page: "support", label: "Help and support" },
];

export function App({ accessToken, customerId }: Props) {
  const [accounts, setAccounts] = useState<AccountSummary[]>([]);
  const [activePage, setActivePage] = useState<PortalPage>("overview");
  const [isLoading, setIsLoading] = useState(true);
  const [error, setError] = useState("");
  const [notice, setNotice] = useState<PageNotice | undefined>();
  const [selectedAccountId, setSelectedAccountId] = useState("");

  const currencies = useMemo(
    () => [...new Set(accounts.map((account) => account.currency))],
    [accounts],
  );
  const preferredCurrency: CurrencyCode = currencies.includes("USD") ? "USD" : currencies[0] ?? "USD";

  const refreshAccounts = useCallback(async () => {
    setIsLoading(true);
    setError("");
    try {
      const result = await loadAccounts(accessToken, customerId);
      setAccounts(result);
      setSelectedAccountId((current) =>
        result.some((account) => account.accountId === current)
          ? current
          : result[0]?.accountId ?? "",
      );
    } catch (reason) {
      setError(reason instanceof Error ? reason.message : "Account data could not be loaded.");
    } finally {
      setIsLoading(false);
    }
  }, [accessToken, customerId]);

  useEffect(() => {
    void refreshAccounts();
  }, [refreshAccounts]);

  function showNotice(nextNotice: PageNotice) {
    setNotice(nextNotice);
    setActivePage("overview");
  }

  function onTransferComplete(paymentId: string) {
    showNotice({
      kind: "success",
      title: "Transfer accepted",
      message: `Payment ${paymentId} was accepted for processing. Review your account activity for its final status.`,
    });
    void refreshAccounts();
  }

  function onLoanComplete(applicationId: string) {
    showNotice({
      kind: "success",
      title: "Application received",
      message: `Loan application ${applicationId} was received. Submission is not an approval or a credit offer.`,
    });
  }

  return (
    <div className="portal-shell">
      <a className="skip-link" href="#main-content">Skip to main content</a>
      <header className="portal-header">
        <a href="#overview" onClick={() => setActivePage("overview")} aria-label="Aurelia home">
          Aurelia
        </a>
        <p>Online banking</p>
        <button type="button" onClick={() => void refreshAccounts()} disabled={isLoading}>
          {isLoading ? "Refreshing…" : "Refresh"}
        </button>
      </header>
      <nav aria-label="Primary navigation">
        <ul>
          {NAVIGATION.map(({ page, label }) => (
            <li key={page}>
              <button
                type="button"
                aria-current={activePage === page ? "page" : undefined}
                onClick={() => {
                  setNotice(undefined);
                  setActivePage(page);
                }}
              >
                {label}
              </button>
            </li>
          ))}
        </ul>
      </nav>
      <main id="main-content">
        <header className="page-title">
          <p>Personal banking</p>
          <h1>{pageTitle(activePage)}</h1>
          <p>Secure access to your accounts and banking services.</p>
        </header>

        {notice && <Notice notice={notice} onDismiss={() => setNotice(undefined)} />}
        {error && (
          <div role="alert" className="error-panel">
            <h2>We could not load your accounts</h2>
            <p>{error}</p>
            <button type="button" onClick={() => void refreshAccounts()}>Try again</button>
          </div>
        )}

        {activePage === "overview" && (
          <section aria-labelledby="overview-heading">
            <h2 id="overview-heading" className="visually-hidden">Account overview</h2>
            {isLoading ? (
              <div className="account-grid" aria-busy="true">
                <AccountCardSkeleton />
                <AccountCardSkeleton />
              </div>
            ) : (
              <AccountPortfolio accounts={accounts} onSelect={setSelectedAccountId} />
            )}
            {selectedAccountId && (
              <p className="selected-account">
                Selected account: {accounts.find((account) => account.accountId === selectedAccountId)?.maskedNumber
                  ?? selectedAccountId.slice(-8)}
              </p>
            )}
            <ServiceHighlights onNavigate={setActivePage} />
          </section>
        )}

        {activePage === "transfer" && (
          <TransferForm
            accessToken={accessToken}
            customerId={customerId}
            accounts={accounts}
            preferredCurrency={preferredCurrency}
            onComplete={onTransferComplete}
          />
        )}
        {activePage === "loan" && (
          <LoanApplicationForm
            accessToken={accessToken}
            customerId={customerId}
            preferredCurrency={preferredCurrency}
            onComplete={onLoanComplete}
          />
        )}
        {activePage === "support" && <SupportCenter />}
      </main>
      <footer>
        <p>For your security, Aurelia will never ask you to disclose a full password by email.</p>
        <p>All balances are provided by the bank's account service and shown in the account currency.</p>
      </footer>
    </div>
  );
}

function Notice({ notice, onDismiss }: { notice: PageNotice; onDismiss: () => void }) {
  return (
    <section className={`notice notice--${notice.kind}`} aria-live="polite">
      <div>
        <h2>{notice.title}</h2>
        <p>{notice.message}</p>
      </div>
      <button type="button" onClick={onDismiss} aria-label="Dismiss notification">Dismiss</button>
    </section>
  );
}

function ServiceHighlights({ onNavigate }: { onNavigate: (page: PortalPage) => void }) {
  return (
    <section aria-labelledby="services-heading">
      <h2 id="services-heading">Banking services</h2>
      <div className="service-grid">
        <article>
          <h3>Move money</h3>
          <p>Transfer between eligible Aurelia accounts.</p>
          <button type="button" onClick={() => onNavigate("transfer")}>Start a transfer</button>
        </article>
        <article>
          <h3>Borrowing</h3>
          <p>Submit an application for an illustrative personal loan.</p>
          <button type="button" onClick={() => onNavigate("loan")}>Explore a loan</button>
        </article>
      </div>
    </section>
  );
}

function SupportCenter() {
  return (
    <section aria-labelledby="support-heading">
      <h2 id="support-heading">Help and support</h2>
      <p>For urgent account access issues, contact the number printed on your bank card.</p>
      <details>
        <summary>Why can a transfer be delayed?</summary>
        <p>Account availability, payment screening, and service maintenance can affect processing time.</p>
      </details>
      <details>
        <summary>Does a submitted loan application mean approval?</summary>
        <p>No. Applications are subject to affordability review, verification, and underwriting.</p>
      </details>
      <details>
        <summary>How do I protect my sign-in?</summary>
        <p>Use a unique passphrase, keep your device updated, and never share one-time codes.</p>
      </details>
    </section>
  );
}

export function pageTitle(page: PortalPage): string {
  switch (page) {
    case "overview":
      return "Your accounts";
    case "transfer":
      return "Transfer money";
    case "loan":
      return "Loan applications";
    case "support":
      return "Help and support";
  }
}
