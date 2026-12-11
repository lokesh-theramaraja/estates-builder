export type CurrencyCode = "USD" | "EUR" | "GBP";
export type AccountStatus = "OPEN" | "FROZEN" | "CLOSED";
export type LoanTerm = 12 | 24 | 36 | 48 | 60 | 120 | 240 | 360;

export type AccountSummary = {
  accountId: string;
  customerId: string;
  currency: CurrencyCode;
  availableBalanceMinor: number;
  status: AccountStatus;
  productName?: string;
  maskedNumber?: string;
  openedAt?: string;
};

export type ActivityStatus = "PENDING" | "POSTED" | "REJECTED" | "REVERSED";
export type ActivityDirection = "CREDIT" | "DEBIT";

export type AccountActivity = {
  activityId: string;
  accountId: string;
  occurredAt: string;
  description: string;
  category: string;
  direction: ActivityDirection;
  amountMinor: number;
  currency: CurrencyCode;
  status: ActivityStatus;
  counterparty?: string;
  reference?: string;
};

export type CustomerProfile = {
  customerId: string;
  displayName: string;
  email: string;
  phone?: string;
  preferredCurrency: CurrencyCode;
  communicationPreferences: CommunicationPreferences;
};

export type CommunicationPreferences = {
  emailStatements: boolean;
  paymentAlerts: boolean;
  loanUpdates: boolean;
  productNews: boolean;
};

export type TransferDraft = {
  sourceAccountId: string;
  destinationAccountId: string;
  amountText: string;
  currency: CurrencyCode;
  reference: string;
  scheduledDate: string;
};

export type LoanDraft = {
  amountText: string;
  currency: CurrencyCode;
  termMonths: LoanTerm;
  purpose: LoanPurpose | "";
  annualIncomeText: string;
  employmentStatus: EmploymentStatus | "";
  consentToCreditCheck: boolean;
};

export type LoanPurpose =
  | "HOME_IMPROVEMENT"
  | "VEHICLE"
  | "DEBT_CONSOLIDATION"
  | "EDUCATION"
  | "SMALL_BUSINESS"
  | "OTHER";

export type EmploymentStatus =
  | "FULL_TIME"
  | "PART_TIME"
  | "SELF_EMPLOYED"
  | "RETIRED"
  | "OTHER";

export type FieldError = {
  field: string;
  message: string;
};

export type PageNotice = {
  kind: "success" | "warning" | "error" | "info";
  title: string;
  message: string;
};

export function currencyFractionDigits(currency: CurrencyCode): number {
  return new Intl.NumberFormat("en", {
    style: "currency",
    currency,
  }).resolvedOptions().maximumFractionDigits ?? 2;
}

export function parseMajorToMinor(
  amountText: string,
  currency: CurrencyCode,
): number | undefined {
  const normalized = amountText.trim().replaceAll(",", "");
  if (!/^(?:0|[1-9]\d*)(?:\.\d+)?$/.test(normalized)) return undefined;
  const fractionDigits = currencyFractionDigits(currency);
  const [whole, fraction = ""] = normalized.split(".");
  if (fraction.length > fractionDigits) return undefined;
  const paddedFraction = fraction.padEnd(fractionDigits, "0");
  const minor = Number(whole) * 10 ** fractionDigits + Number(paddedFraction || "0");
  return Number.isSafeInteger(minor) ? minor : undefined;
}

export function formatMinor(
  amountMinor: number,
  currency: CurrencyCode,
  locale?: string,
): string {
  if (!Number.isSafeInteger(amountMinor)) throw new RangeError("Amount must be a safe integer");
  const divisor = 10 ** currencyFractionDigits(currency);
  return new Intl.NumberFormat(locale, {
    style: "currency",
    currency,
  }).format(amountMinor / divisor);
}

export function signedAmount(activity: AccountActivity): number {
  return activity.direction === "DEBIT" ? -activity.amountMinor : activity.amountMinor;
}

export function compareActivityNewestFirst(
  left: AccountActivity,
  right: AccountActivity,
): number {
  const byDate = Date.parse(right.occurredAt) - Date.parse(left.occurredAt);
  return byDate || left.activityId.localeCompare(right.activityId);
}

export function matchesActivityQuery(
  activity: AccountActivity,
  query: string,
): boolean {
  const normalized = query.trim().toLocaleLowerCase();
  if (!normalized) return true;
  return [
    activity.description,
    activity.category,
    activity.counterparty ?? "",
    activity.reference ?? "",
    activity.status,
  ].some((value) => value.toLocaleLowerCase().includes(normalized));
}

export function isCurrency(value: string): value is CurrencyCode {
  return value === "USD" || value === "EUR" || value === "GBP";
}

export function isAccountSelectable(account: AccountSummary): boolean {
  return account.status === "OPEN" && account.availableBalanceMinor >= 0;
}

export function getDefaultTransferDraft(
  accounts: AccountSummary[],
  preferredCurrency: CurrencyCode,
): TransferDraft {
  const eligible = accounts.filter(isAccountSelectable);
  const source = eligible.find((account) => account.currency === preferredCurrency) ?? eligible[0];
  const destination = eligible.find(
    (account) => account.accountId !== source?.accountId && account.currency === source?.currency,
  );
  return {
    sourceAccountId: source?.accountId ?? "",
    destinationAccountId: destination?.accountId ?? "",
    amountText: "",
    currency: source?.currency ?? preferredCurrency,
    reference: "",
    scheduledDate: "",
  };
}

export function monthlyPaymentEstimate(
  principalMinor: number,
  annualRatePercent: number,
  months: number,
): number {
  if (!Number.isSafeInteger(principalMinor) || principalMinor <= 0) {
    throw new RangeError("Principal must be a positive safe integer");
  }
  if (!Number.isFinite(annualRatePercent) || annualRatePercent < 0) {
    throw new RangeError("Annual rate cannot be negative");
  }
  if (!Number.isInteger(months) || months < 1 || months > 600) {
    throw new RangeError("Term must be between 1 and 600 months");
  }
  const monthlyRate = annualRatePercent / 100 / 12;
  if (monthlyRate === 0) return Math.ceil(principalMinor / months);
  const factor = (1 + monthlyRate) ** months;
  return Math.ceil((principalMinor * monthlyRate * factor) / (factor - 1));
}

export function calculateDebtToIncomePercent(
  monthlyDebtMinor: number,
  monthlyIncomeMinor: number,
): number | undefined {
  if (
    !Number.isSafeInteger(monthlyDebtMinor) ||
    !Number.isSafeInteger(monthlyIncomeMinor) ||
    monthlyDebtMinor < 0 ||
    monthlyIncomeMinor <= 0
  ) {
    return undefined;
  }
  return Math.round((monthlyDebtMinor / monthlyIncomeMinor) * 10_000) / 100;
}

export function activityDateLabel(value: string, locale?: string): string {
  const date = new Date(value);
  if (Number.isNaN(date.getTime())) return "Date unavailable";
  return new Intl.DateTimeFormat(locale, {
    dateStyle: "medium",
    timeStyle: "short",
  }).format(date);
}

export function maskAccountNumber(value: string): string {
  const digits = value.replace(/\D/g, "");
  return digits.length <= 4 ? digits : `•••• ${digits.slice(-4)}`;
}
