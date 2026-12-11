# Data model

```mermaid
erDiagram
    Facility ||--o{ CollateralAsset : secures
    CollateralAsset ||--o{ Valuation : valued by
    CollateralAsset ||--o{ Lien : encumbered by
    Facility ||--o{ ReleaseCase : authorizes
    CollateralAsset ||--o{ ReleaseCase : released through
```

| Entity | Logical key | Relationship |
|---|---|---|
| `Facility` | `facility_id` | one Facility secures many CollateralAsset; one Facility authorizes many ReleaseCase |
| `CollateralAsset` | `collateral_asset_id` | many CollateralAsset secures one Facility; one CollateralAsset valued by many Valuation; one CollateralAsset encumbered by many Lien; one CollateralAsset released through many ReleaseCase |
| `Valuation` | `valuation_id` | many Valuation valued by one CollateralAsset |
| `Lien` | `lien_id` | many Lien encumbered by one CollateralAsset |
| `ReleaseCase` | `release_case_id` | many ReleaseCase authorizes one Facility; many ReleaseCase released through one CollateralAsset |

Domain identifiers are stable within the application; relationships use the listed business keys and preserve the source references required for review.
