from __future__ import annotations

from dataclasses import dataclass
from decimal import Decimal

from lending_domain import EmploymentStatus, LoanPurpose


@dataclass(frozen=True, slots=True)
class LoanProduct:
    product_code: str
    display_name: str
    purpose: LoanPurpose
    minimum_amount_minor: int
    maximum_amount_minor: int
    minimum_term_months: int
    maximum_term_months: int
    base_rate_percent: Decimal
    supported_currencies: frozenset[str]
    allowed_employment_statuses: frozenset[EmploymentStatus]
    active: bool

    def __post_init__(self) -> None:
        if not self.product_code.isupper() or not self.product_code.replace("_", "").isalnum():
            raise ValueError("Product code must use uppercase letters, digits, or underscores")
        if not self.display_name.strip() or len(self.display_name) > 80:
            raise ValueError("Product name must contain 1-80 characters")
        if self.minimum_amount_minor < 100_000 or self.maximum_amount_minor < self.minimum_amount_minor:
            raise ValueError("Product amount range is invalid")
        if not 6 <= self.minimum_term_months <= self.maximum_term_months <= 360:
            raise ValueError("Product term range is invalid")
        if not Decimal(0) <= self.base_rate_percent <= Decimal(100):
            raise ValueError("Product rate is invalid")
        if not self.supported_currencies:
            raise ValueError("Product must support at least one currency")


@dataclass(frozen=True, slots=True)
class ProductEligibility:
    eligible: bool
    product_code: str
    reasons: tuple[str, ...]
    indicative_rate_percent: Decimal | None


class LoanProductCatalog:
    def __init__(self, products: tuple[LoanProduct, ...] | None = None) -> None:
        self._products = {
            product.product_code: product
            for product in products or standard_products()
        }
        if not self._products:
            raise ValueError("Loan catalog must contain at least one product")

    def list_active(self, currency: str | None = None) -> tuple[LoanProduct, ...]:
        products = [
            product for product in self._products.values()
            if product.active and (currency is None or currency in product.supported_currencies)
        ]
        return tuple(sorted(products, key=lambda item: item.display_name))

    def get(self, product_code: str) -> LoanProduct:
        try:
            return self._products[product_code]
        except KeyError as exc:
            raise LookupError("Loan product does not exist") from exc

    def eligibility(
        self,
        product_code: str,
        purpose: LoanPurpose,
        amount_minor: int,
        term_months: int,
        currency: str,
        employment_status: EmploymentStatus,
    ) -> ProductEligibility:
        product = self.get(product_code)
        reasons: list[str] = []
        if not product.active:
            reasons.append("PRODUCT_INACTIVE")
        if product.purpose != purpose:
            reasons.append("PURPOSE_NOT_SUPPORTED")
        if not product.minimum_amount_minor <= amount_minor <= product.maximum_amount_minor:
            reasons.append("AMOUNT_OUTSIDE_PRODUCT_RANGE")
        if not product.minimum_term_months <= term_months <= product.maximum_term_months:
            reasons.append("TERM_OUTSIDE_PRODUCT_RANGE")
        if currency not in product.supported_currencies:
            reasons.append("CURRENCY_NOT_SUPPORTED")
        if employment_status not in product.allowed_employment_statuses:
            reasons.append("EMPLOYMENT_STATUS_NOT_SUPPORTED")
        return ProductEligibility(
            eligible=not reasons,
            product_code=product.product_code,
            reasons=tuple(reasons),
            indicative_rate_percent=product.base_rate_percent if not reasons else None,
        )

    def replace(self, product: LoanProduct) -> None:
        if product.product_code not in self._products:
            raise LookupError("Cannot replace a product that is not in the catalog")
        self._products[product.product_code] = product


def standard_products() -> tuple[LoanProduct, ...]:
    personal_employment = frozenset({
        EmploymentStatus.FULL_TIME,
        EmploymentStatus.PART_TIME,
        EmploymentStatus.SELF_EMPLOYED,
        EmploymentStatus.RETIRED,
        EmploymentStatus.OTHER,
    })
    return (
        LoanProduct(
            "PERSONAL_FLEX",
            "Personal Flex Loan",
            LoanPurpose.OTHER,
            100_000,
            10_000_000,
            6,
            84,
            Decimal("12.50"),
            frozenset({"USD", "EUR", "GBP"}),
            personal_employment,
            True,
        ),
        LoanProduct(
            "HOME_IMPROVEMENT",
            "Home Improvement Loan",
            LoanPurpose.HOME_IMPROVEMENT,
            500_000,
            50_000_000,
            12,
            240,
            Decimal("9.25"),
            frozenset({"USD", "EUR", "GBP"}),
            personal_employment,
            True,
        ),
        LoanProduct(
            "VEHICLE_FINANCE",
            "Vehicle Finance",
            LoanPurpose.VEHICLE,
            500_000,
            30_000_000,
            12,
            120,
            Decimal("10.75"),
            frozenset({"USD", "EUR", "GBP"}),
            personal_employment,
            True,
        ),
        LoanProduct(
            "BUSINESS_START",
            "Small Business Starter",
            LoanPurpose.SMALL_BUSINESS,
            1_000_000,
            50_000_000,
            12,
            120,
            Decimal("14.00"),
            frozenset({"USD", "GBP"}),
            frozenset({EmploymentStatus.SELF_EMPLOYED}),
            True,
        ),
        LoanProduct(
            "DEBT_REFINANCE",
            "Debt Consolidation",
            LoanPurpose.DEBT_CONSOLIDATION,
            250_000,
            25_000_000,
            12,
            120,
            Decimal("11.50"),
            frozenset({"USD", "EUR", "GBP"}),
            personal_employment,
            False,
        ),
    )


def purpose_display_name(purpose: LoanPurpose) -> str:
    return {
        LoanPurpose.HOME_IMPROVEMENT: "Home improvement",
        LoanPurpose.VEHICLE: "Vehicle",
        LoanPurpose.DEBT_CONSOLIDATION: "Debt consolidation",
        LoanPurpose.EDUCATION: "Education",
        LoanPurpose.SMALL_BUSINESS: "Small business",
        LoanPurpose.OTHER: "Other",
    }[purpose]
