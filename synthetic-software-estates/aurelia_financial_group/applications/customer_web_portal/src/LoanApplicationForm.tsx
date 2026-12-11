import React, { FormEvent, useMemo, useState } from "react";
import {
  CurrencyCode,
  EmploymentStatus,
  formatMinor,
  LoanDraft,
  LoanPurpose,
  monthlyPaymentEstimate,
  parseMajorToMinor,
} from "./domain";
import { submitLoanApplication } from "./api";

type Props = {
  accessToken: string;
  customerId: string;
  preferredCurrency: CurrencyCode;
  onComplete: (applicationId: string) => void;
};

const PURPOSES: Array<{ value: LoanPurpose; label: string }> = [
  { value: "HOME_IMPROVEMENT", label: "Home improvement" },
  { value: "VEHICLE", label: "Vehicle" },
  { value: "DEBT_CONSOLIDATION", label: "Debt consolidation" },
  { value: "EDUCATION", label: "Education" },
  { value: "SMALL_BUSINESS", label: "Small business" },
  { value: "OTHER", label: "Other" },
];

const EMPLOYMENT_STATUSES: Array<{ value: EmploymentStatus; label: string }> = [
  { value: "FULL_TIME", label: "Employed full time" },
  { value: "PART_TIME", label: "Employed part time" },
  { value: "SELF_EMPLOYED", label: "Self-employed" },
  { value: "RETIRED", label: "Retired" },
  { value: "OTHER", label: "Other" },
];

const TERMS = [12, 24, 36, 48, 60, 120, 240, 360] as const;
const ILLUSTRATIVE_ANNUAL_RATE = 12.5;

export function LoanApplicationForm({
  accessToken,
  customerId,
  preferredCurrency,
  onComplete,
}: Props) {
  const [draft, setDraft] = useState<LoanDraft>({
    amountText: "",
    currency: preferredCurrency,
    termMonths: 36,
    purpose: "",
    annualIncomeText: "",
    employmentStatus: "",
    consentToCreditCheck: false,
  });
  const [submitting, setSubmitting] = useState(false);
  const [error, setError] = useState("");

  const requestedAmountMinor = parseMajorToMinor(draft.amountText, draft.currency);
  const annualIncomeMinor = parseMajorToMinor(draft.annualIncomeText, draft.currency);
  const monthlyEstimate = useMemo(() => {
    if (!requestedAmountMinor || requestedAmountMinor < 100_000) return undefined;
    try {
      return monthlyPaymentEstimate(
        requestedAmountMinor,
        ILLUSTRATIVE_ANNUAL_RATE,
        draft.termMonths,
      );
    } catch {
      return undefined;
    }
  }, [requestedAmountMinor, draft.termMonths]);

  function update<K extends keyof LoanDraft>(key: K, value: LoanDraft[K]) {
    setDraft((current) => ({ ...current, [key]: value }));
    setError("");
  }

  function validate(): string {
    if (!requestedAmountMinor || requestedAmountMinor < 100_000) {
      return "Enter a loan amount of at least 1,000.00.";
    }
    if (requestedAmountMinor > 50_000_000) {
      return "Requested amount exceeds the sample application limit.";
    }
    if (!annualIncomeMinor || annualIncomeMinor <= 0) {
      return "Enter your gross annual income.";
    }
    if (!draft.purpose) return "Choose the main purpose of the loan.";
    if (!draft.employmentStatus) return "Choose your current employment status.";
    if (!draft.consentToCreditCheck) {
      return "Consent is required before this sample can submit an application.";
    }
    return "";
  }

  async function handleSubmit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    const validationError = validate();
    if (validationError || !requestedAmountMinor || !annualIncomeMinor || !draft.purpose || !draft.employmentStatus) {
      setError(validationError || "Review the application details.");
      return;
    }
    setSubmitting(true);
    setError("");
    try {
      const application = await submitLoanApplication(accessToken, crypto.randomUUID(), {
        customerId,
        requestedAmountMinor,
        currency: draft.currency,
        termMonths: draft.termMonths,
        correlationId: crypto.randomUUID(),
        purpose: draft.purpose,
        annualIncomeMinor,
        employmentStatus: draft.employmentStatus,
        consentToCreditCheck: true,
      });
      onComplete(application.loanApplicationId);
    } catch (reason) {
      setError(reason instanceof Error ? reason.message : "Application could not be submitted.");
    } finally {
      setSubmitting(false);
    }
  }

  return (
    <form onSubmit={handleSubmit} aria-labelledby="loan-heading" noValidate>
      <h2 id="loan-heading">Start a loan application</h2>
      <p>Submission begins an application; it is not a credit approval or loan offer.</p>

      <label htmlFor="loan-purpose">Loan purpose</label>
      <select
        id="loan-purpose"
        value={draft.purpose}
        onChange={(event) => update("purpose", event.currentTarget.value as LoanPurpose | "")}
        required
      >
        <option value="">Select a purpose</option>
        {PURPOSES.map((purpose) => (
          <option value={purpose.value} key={purpose.value}>{purpose.label}</option>
        ))}
      </select>

      <label htmlFor="loan-amount">Requested amount ({draft.currency})</label>
      <input
        id="loan-amount"
        inputMode="decimal"
        value={draft.amountText}
        onChange={(event) => update("amountText", event.currentTarget.value)}
        aria-describedby="loan-amount-guidance"
        required
      />
      <p id="loan-amount-guidance">Sample applications accept amounts from 1,000 to 500,000.</p>

      <label htmlFor="loan-term">Repayment term</label>
      <select
        id="loan-term"
        value={draft.termMonths}
        onChange={(event) => update("termMonths", Number(event.currentTarget.value) as LoanDraft["termMonths"])}
      >
        {TERMS.map((months) => (
          <option value={months} key={months}>
            {months < 12 ? `${months} months` : `${months / 12} years`}
          </option>
        ))}
      </select>

      <label htmlFor="annual-income">Gross annual income ({draft.currency})</label>
      <input
        id="annual-income"
        inputMode="decimal"
        value={draft.annualIncomeText}
        onChange={(event) => update("annualIncomeText", event.currentTarget.value)}
        required
      />

      <label htmlFor="employment-status">Employment status</label>
      <select
        id="employment-status"
        value={draft.employmentStatus}
        onChange={(event) => update("employmentStatus", event.currentTarget.value as EmploymentStatus | "")}
        required
      >
        <option value="">Select a status</option>
        {EMPLOYMENT_STATUSES.map((status) => (
          <option value={status.value} key={status.value}>{status.label}</option>
        ))}
      </select>

      {monthlyEstimate !== undefined && (
        <aside aria-label="Illustrative repayment estimate">
          <h3>Illustrative monthly repayment</h3>
          <p>{formatMinor(monthlyEstimate, draft.currency)}</p>
          <p>
            Example only, using a non-binding sample rate of {ILLUSTRATIVE_ANNUAL_RATE}%.
            Actual rates, fees, eligibility, and repayment amounts depend on underwriting.
          </p>
        </aside>
      )}

      <label>
        <input
          type="checkbox"
          checked={draft.consentToCreditCheck}
          onChange={(event) => update("consentToCreditCheck", event.currentTarget.checked)}
        />
        I consent to the sample credit-assessment workflow.
      </label>
      {error && <p role="alert">{error}</p>}
      <button type="submit" disabled={submitting}>
        {submitting ? "Submitting application…" : "Submit application"}
      </button>
    </form>
  );
}
