# Data model

```mermaid
erDiagram
    Applicant ||--o{ HouseholdMember : includes
    Applicant ||--o{ BenefitCase : submits
    BenefitCase ||--o{ IncomeEvidence : assessed from
    BenefitCase ||--o{ Decision : receives
```

| Entity | Logical key | Relationship |
|---|---|---|
| `Applicant` | `applicant_id` | one Applicant includes many HouseholdMember; one Applicant submits many BenefitCase |
| `HouseholdMember` | `household_member_id` | many HouseholdMember includes one Applicant |
| `IncomeEvidence` | `income_evidence_id` | many IncomeEvidence assessed from one BenefitCase |
| `BenefitCase` | `benefit_case_id` | many BenefitCase submits one Applicant; one BenefitCase assessed from many IncomeEvidence; one BenefitCase receives many Decision |
| `Decision` | `decision_id` | many Decision receives one BenefitCase |

Domain identifiers are stable within the application; relationships use the listed business keys and preserve the source references required for review.
