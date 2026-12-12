import {
  AccountActivity,
  calculateDebtToIncomePercent,
  matchesActivityQuery,
  monthlyPaymentEstimate,
  parseMajorToMinor,
} from "../src/domain";

declare function require(moduleName: string): {
  readFileSync(path: string, encoding: string): string;
};
declare const process: { cwd(): string };

type Scenario = {
  scenarioId: string;
  customerReference: string;
  currency: "USD" | "EUR" | "GBP";
  amountText: string;
  expectedMinor: number | null;
  principalMinor: number;
  annualRatePercent: number;
  termMonths: number;
  expectedPaymentMinor: number;
  monthlyDebtMinor: number;
  monthlyIncomeMinor: number;
  expectedDtiPercent: number;
  transferAmountMinor: number;
  sourceBalanceMinor: number;
  expectedTransferAvailable: boolean;
  query: string;
  description: string;
  category: string;
  expectedMatch: boolean;
  channel: string;
  statementWindow: string;
};

function assert(condition: unknown, message: string): asserts condition {
  if (!condition) throw new Error(message);
}

function loadCorpus(): Scenario[] {
  const fs = require("node:fs");
  const content = fs.readFileSync(
    `${process.cwd()}/testdata/portal_scenarios.jsonl`,
    "utf8",
  );
  return content.trim().split(/\r?\n/).map((line) => JSON.parse(line) as Scenario);
}

function runCorpus(): void {
  const rows = loadCorpus();
  assert(rows.length >= 2_500, "portal corpus is too small");
  const identifiers = new Set<string>();

  for (const row of rows) {
    assert(/^WEB-[0-9]{6}$/.test(row.scenarioId), "scenario ID format is invalid");
    assert(/^customer-portal-[0-9]{6}$/.test(row.customerReference), "customer reference is invalid");
    assert(!identifiers.has(row.scenarioId), `duplicate ${row.scenarioId}`);
    identifiers.add(row.scenarioId);
    assert(["WEB", "MOBILE", "BRANCH", "PARTNER"].includes(row.channel), "channel is invalid");
    assert(/^2026-(0[1-9]|1[0-2])$/.test(row.statementWindow), "statement window is invalid");
    assert(Number.isSafeInteger(row.principalMinor) && row.principalMinor > 0, "principal is invalid");
    assert(row.termMonths >= 1 && row.termMonths <= 600, "term is outside calculator bounds");

    const parsed = parseMajorToMinor(row.amountText, row.currency);
    assert((parsed ?? null) === row.expectedMinor, `${row.scenarioId}: amount parser mismatch`);
    const payment = monthlyPaymentEstimate(
      row.principalMinor,
      row.annualRatePercent,
      row.termMonths,
    );
    assert(payment === row.expectedPaymentMinor, `${row.scenarioId}: payment estimate mismatch`);
    const dti = calculateDebtToIncomePercent(row.monthlyDebtMinor, row.monthlyIncomeMinor);
    assert(dti === row.expectedDtiPercent, `${row.scenarioId}: DTI calculation mismatch`);
    assert(
      row.transferAmountMinor > 0 && row.transferAmountMinor <= 10_000_000,
      "fixture transfer amount is outside portal limit",
    );
    const eligible = row.transferAmountMinor <= row.sourceBalanceMinor;
    assert(
      eligible === row.expectedTransferAvailable,
      `${row.scenarioId}: transfer availability and boundary case disagree`,
    );

    const activity: AccountActivity = {
      activityId: row.scenarioId,
      accountId: `acct-${row.scenarioId}`,
      occurredAt: "2026-03-10T12:00:00Z",
      description: row.description,
      category: row.category,
      direction: "DEBIT",
      amountMinor: row.transferAmountMinor,
      currency: row.currency,
      status: "POSTED",
      reference: row.scenarioId,
    };
    assert(
      matchesActivityQuery(activity, row.query) === row.expectedMatch,
      `${row.scenarioId}: activity search mismatch`,
    );
  }
  assert(identifiers.size === rows.length, "not every corpus row was checked");
  console.log(`Validated ${rows.length} portal business scenarios.`);
}

runCorpus();
