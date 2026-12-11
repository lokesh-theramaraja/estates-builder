# Data model

```mermaid
erDiagram
    Patient ||--o{ Referral : has
    ServiceLine ||--o{ Referral : receives
    Referral ||--o{ AppointmentOffer : offered through
    Provider ||--o{ AppointmentOffer : fulfills
```

| Entity | Logical key | Relationship |
|---|---|---|
| `Referral` | `referral_id` | many Referral has one Patient; many Referral receives one ServiceLine; one Referral offered through many AppointmentOffer |
| `Patient` | `patient_id` | one Patient has many Referral |
| `ServiceLine` | `service_line_id` | one ServiceLine receives many Referral |
| `AppointmentOffer` | `appointment_offer_id` | many AppointmentOffer offered through one Referral; many AppointmentOffer fulfills one Provider |
| `Provider` | `provider_id` | one Provider fulfills many AppointmentOffer |

Domain identifiers are stable within the application; relationships use the listed business keys and preserve the source references required for review.
