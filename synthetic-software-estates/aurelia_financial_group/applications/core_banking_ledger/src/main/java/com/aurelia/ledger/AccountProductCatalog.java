package com.aurelia.ledger;

import java.util.ArrayList;
import java.util.Comparator;
import java.util.EnumSet;
import java.util.HashMap;
import java.util.List;
import java.util.Map;
import java.util.Optional;
import java.util.Set;

public final class AccountProductCatalog {
    public enum Segment {
        PERSONAL,
        SOLE_TRADER,
        SMALL_BUSINESS
    }

    public enum Feature {
        DEBIT_CARD,
        DIRECT_DEBIT,
        OVERDRAFT_REVIEW,
        INTEREST_BEARING,
        BUSINESS_STATEMENTS,
        MULTI_USER_ACCESS
    }

    public enum ProductStatus {
        ACTIVE,
        SUSPENDED,
        RETIRED
    }

    public record Product(
            String code,
            String displayName,
            String description,
            Set<Segment> eligibleSegments,
            Set<String> supportedCurrencies,
            long minimumOpeningBalanceMinor,
            long maximumOpeningBalanceMinor,
            long dailyTransferLimitMinor,
            int interestRateBasisPoints,
            ProductStatus status,
            Set<Feature> features) {
        public Product {
            if (code == null || !code.matches("[A-Z][A-Z0-9_]{2,31}")) {
                throw new IllegalArgumentException("Product code must be a stable uppercase identifier");
            }
            if (displayName == null || displayName.isBlank() || displayName.length() > 80) {
                throw new IllegalArgumentException("Display name must contain 1-80 characters");
            }
            if (description == null || description.isBlank() || description.length() > 500) {
                throw new IllegalArgumentException("Description must contain 1-500 characters");
            }
            if (eligibleSegments == null || eligibleSegments.isEmpty()) {
                throw new IllegalArgumentException("At least one customer segment is required");
            }
            if (supportedCurrencies == null || supportedCurrencies.isEmpty()) {
                throw new IllegalArgumentException("At least one currency is required");
            }
            supportedCurrencies = Set.copyOf(supportedCurrencies);
            eligibleSegments = Set.copyOf(eligibleSegments);
            features = features == null ? Set.of() : Set.copyOf(features);
            if (minimumOpeningBalanceMinor < 0
                    || maximumOpeningBalanceMinor < minimumOpeningBalanceMinor) {
                throw new IllegalArgumentException("Opening balance range is invalid");
            }
            if (dailyTransferLimitMinor <= 0) {
                throw new IllegalArgumentException("Daily transfer limit must be positive");
            }
            if (interestRateBasisPoints < 0 || interestRateBasisPoints > 10_000) {
                throw new IllegalArgumentException("Interest rate must be between 0 and 100 percent");
            }
            if (status == null) {
                throw new IllegalArgumentException("Product status is required");
            }
        }

        public boolean supportsCurrency(String currency) {
            return currency != null && supportedCurrencies.contains(currency);
        }

        public boolean isEligibleFor(Segment segment) {
            return status == ProductStatus.ACTIVE && eligibleSegments.contains(segment);
        }

        public boolean allowsOpeningBalance(long amountMinor) {
            return amountMinor >= minimumOpeningBalanceMinor
                    && amountMinor <= maximumOpeningBalanceMinor;
        }

        public long annualInterestEstimateMinor(long principalMinor) {
            if (!features.contains(Feature.INTEREST_BEARING)) {
                return 0;
            }
            if (principalMinor < 0) {
                throw new IllegalArgumentException("Principal cannot be negative");
            }
            return Math.multiplyExact(principalMinor, interestRateBasisPoints) / 10_000;
        }
    }

    public record ProductApplication(
            String productCode,
            Segment customerSegment,
            String currency,
            long openingBalanceMinor) {}

    public record EligibilityResult(
            boolean eligible,
            List<String> reasons,
            Optional<Product> product) {
        public EligibilityResult {
            reasons = List.copyOf(reasons);
            product = product == null ? Optional.empty() : product;
        }
    }

    private final Map<String, Product> products = new HashMap<>();

    public AccountProductCatalog(List<Product> initialProducts) {
        if (initialProducts == null || initialProducts.isEmpty()) {
            throw new IllegalArgumentException("Catalog must contain at least one product");
        }
        for (Product product : initialProducts) {
            if (products.putIfAbsent(product.code(), product) != null) {
                throw new IllegalArgumentException("Duplicate product code: " + product.code());
            }
        }
    }

    public static AccountProductCatalog standardCatalog() {
        Set<String> currencies = Set.of("USD", "EUR", "GBP");
        return new AccountProductCatalog(List.of(
                new Product(
                        "AUR_CURRENT",
                        "Everyday Current",
                        "A transaction account for daily personal banking.",
                        EnumSet.of(Segment.PERSONAL),
                        currencies,
                        0,
                        100_000_000,
                        2_500_000,
                        0,
                        ProductStatus.ACTIVE,
                        EnumSet.of(Feature.DEBIT_CARD, Feature.DIRECT_DEBIT)),
                new Product(
                        "AUR_SAVER",
                        "Flexible Saver",
                        "An interest-bearing personal savings account.",
                        EnumSet.of(Segment.PERSONAL),
                        currencies,
                        1_000,
                        250_000_000,
                        500_000,
                        250,
                        ProductStatus.ACTIVE,
                        EnumSet.of(Feature.INTEREST_BEARING)),
                new Product(
                        "AUR_BUSINESS",
                        "Business Operating",
                        "A cash management account for small businesses.",
                        EnumSet.of(Segment.SOLE_TRADER, Segment.SMALL_BUSINESS),
                        currencies,
                        10_000,
                        1_000_000_000,
                        10_000_000,
                        0,
                        ProductStatus.ACTIVE,
                        EnumSet.of(
                                Feature.DEBIT_CARD,
                                Feature.DIRECT_DEBIT,
                                Feature.BUSINESS_STATEMENTS,
                                Feature.MULTI_USER_ACCESS)),
                new Product(
                        "AUR_LEGACY",
                        "Legacy Saver",
                        "A retired product retained for historical servicing.",
                        EnumSet.of(Segment.PERSONAL),
                        currencies,
                        0,
                        100_000_000,
                        250_000,
                        100,
                        ProductStatus.RETIRED,
                        EnumSet.of(Feature.INTEREST_BEARING))));
    }

    public synchronized Product get(String code) {
        Product product = products.get(code);
        if (product == null) {
            throw new IllegalArgumentException("Unknown account product");
        }
        return product;
    }

    public synchronized List<Product> listActive() {
        return products.values().stream()
                .filter(product -> product.status() == ProductStatus.ACTIVE)
                .sorted(Comparator.comparing(Product::displayName))
                .toList();
    }

    public synchronized List<Product> eligibleProducts(Segment segment, String currency) {
        if (segment == null || currency == null) {
            throw new IllegalArgumentException("Segment and currency are required");
        }
        return listActive().stream()
                .filter(product -> product.isEligibleFor(segment))
                .filter(product -> product.supportsCurrency(currency))
                .toList();
    }

    public synchronized EligibilityResult evaluate(ProductApplication application) {
        if (application == null) {
            throw new IllegalArgumentException("Product application is required");
        }
        Product product;
        try {
            product = get(application.productCode());
        } catch (IllegalArgumentException exception) {
            return new EligibilityResult(false, List.of("PRODUCT_NOT_FOUND"), Optional.empty());
        }
        List<String> reasons = new ArrayList<>();
        if (product.status() != ProductStatus.ACTIVE) {
            reasons.add("PRODUCT_NOT_ACTIVE");
        }
        if (!product.isEligibleFor(application.customerSegment())) {
            reasons.add("CUSTOMER_SEGMENT_NOT_ELIGIBLE");
        }
        if (!product.supportsCurrency(application.currency())) {
            reasons.add("CURRENCY_NOT_SUPPORTED");
        }
        if (!product.allowsOpeningBalance(application.openingBalanceMinor())) {
            reasons.add("OPENING_BALANCE_OUTSIDE_PRODUCT_RANGE");
        }
        return new EligibilityResult(reasons.isEmpty(), reasons, Optional.of(product));
    }

    public synchronized void replace(Product replacement) {
        if (replacement == null) {
            throw new IllegalArgumentException("Replacement product is required");
        }
        if (!products.containsKey(replacement.code())) {
            throw new IllegalArgumentException("Cannot replace an unknown product");
        }
        products.put(replacement.code(), replacement);
    }

    public synchronized Map<ProductStatus, Long> countByStatus() {
        Map<ProductStatus, Long> counts = new HashMap<>();
        for (Product product : products.values()) {
            counts.merge(product.status(), 1L, Long::sum);
        }
        return Map.copyOf(counts);
    }
}
