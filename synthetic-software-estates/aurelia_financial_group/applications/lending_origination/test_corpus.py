import json
from decimal import Decimal
from pathlib import Path
from uuid import UUID

from application_workflow import LoanWorkflow
from lending_domain import EmploymentStatus, FinancialSnapshot, LoanPurpose
from repayment_schedule import monthly_payment_minor
from underwriting import UnderwritingInput, assess_application


CORPUS = Path(__file__).parent / "testdata" / "loan_scenarios.jsonl"


def test_loan_scenario_corpus_checks_intake_underwriting_and_repayment() -> None:
    rows = [json.loads(line) for line in CORPUS.read_text(encoding="utf-8").splitlines()]
    assert len(rows) >= 2_500
    seen: set[str] = set()
    customer_ids: set[UUID] = set()
    submitted = 0
    rejected = 0

    for row in rows:
        scenario_id = row["scenarioId"]
        assert scenario_id.startswith("LND-")
        assert scenario_id not in seen
        seen.add(scenario_id)
        assert row["channel"] in {"BRANCH", "MOBILE", "WEB", "PARTNER"}
        assert row["region"] in {"NA", "EU", "AP"}
        assert row["productCode"] in {
            "PERSONAL_FLEX", "VEHICLE_FINANCE", "HOME_REPAIR", "EDUCATION"
        }
        assert row["annualIncomeMinor"] > 0
        assert row["monthlyDebtMinor"] >= 0
        assert row["termMonths"] in {6, 12, 24, 36, 48, 60, 120, 240, 360}

        customer_id = UUID(row["customerId"])
        assert customer_id not in customer_ids
        customer_ids.add(customer_id)
        if not row["submissionAccepted"]:
            try:
                LoanWorkflow().create(
                    customer_id=customer_id,
                    purpose=LoanPurpose(row["purpose"]),
                    employment_status=EmploymentStatus(row["employmentStatus"]),
                    annual_income_minor=row["annualIncomeMinor"],
                    monthly_debt_minor=row["monthlyDebtMinor"],
                    requested_amount_minor=row["requestedAmountMinor"],
                    currency=row["currency"],
                    term_months=row["termMonths"],
                    correlation_id=row["correlationId"],
                    risk_decision=row["riskDecision"],
                    idempotency_key=row["idempotencyKey"],
                )
            except ValueError as error:
                assert row["expectedRejectionReason"] in str(error), scenario_id
                assert row["expectedUnderwriting"] is None
                rejected += 1
                continue
            raise AssertionError(f"{scenario_id}: invalid intake request was accepted")

        workflow = LoanWorkflow()
        case = workflow.create(
            customer_id=customer_id,
            purpose=LoanPurpose(row["purpose"]),
            employment_status=EmploymentStatus(row["employmentStatus"]),
            annual_income_minor=row["annualIncomeMinor"],
            monthly_debt_minor=row["monthlyDebtMinor"],
            requested_amount_minor=row["requestedAmountMinor"],
            currency=row["currency"],
            term_months=row["termMonths"],
            correlation_id=row["correlationId"],
            risk_decision=row["riskDecision"],
            idempotency_key=row["idempotencyKey"],
        )
        assert case.status.value == "SUBMITTED"
        assert case.customer_id == customer_id
        assert row["expectedUnderwriting"] in {"APPROVE", "REFER", "DECLINE"}

        snapshot = FinancialSnapshot(
            annual_income_minor=row["annualIncomeMinor"],
            monthly_debt_minor=row["monthlyDebtMinor"],
            requested_amount_minor=row["requestedAmountMinor"],
            term_months=row["termMonths"],
            currency=row["currency"],
        )
        decision = assess_application(
            UnderwritingInput(
                financials=snapshot,
                employment_status=EmploymentStatus(row["employmentStatus"]),
                customer_active=row["customerActive"],
                customer_age_days=row["customerAgeDays"],
                identity_verified=row["identityVerified"],
                risk_decision=row["riskDecision"],
                required_documents_complete=row["documentsComplete"],
                existing_delinquency=row["existingDelinquency"],
            )
        )
        assert decision.outcome.value == row["expectedUnderwriting"], scenario_id
        assert decision.policy_version == row["policyVersion"]
        assert str(decision.debt_to_income_percent) == row["expectedDtiPercent"]
        expected_payment = monthly_payment_minor(
            row["requestedAmountMinor"],
            Decimal(row["annualRatePercent"]),
            row["termMonths"],
        )
        assert expected_payment == row["expectedMonthlyPaymentMinor"]
        if decision.outcome.value == "APPROVE":
            assert decision.monthly_payment_minor is not None
            assert decision.monthly_payment_minor > 0
        submitted += 1

    assert len(seen) == len(rows)
    assert submitted > 1_500
    assert rejected > 100
