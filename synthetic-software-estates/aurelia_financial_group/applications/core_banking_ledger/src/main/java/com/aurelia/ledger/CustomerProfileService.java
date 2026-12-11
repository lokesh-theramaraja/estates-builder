package com.aurelia.ledger;

import java.time.Instant;
import java.util.ArrayList;
import java.util.Comparator;
import java.util.HashMap;
import java.util.List;
import java.util.Locale;
import java.util.Map;
import java.util.Objects;
import java.util.UUID;
import java.util.regex.Pattern;

public final class CustomerProfileService {
    public enum VerificationStatus {
        NOT_STARTED,
        PENDING,
        VERIFIED,
        REVIEW_REQUIRED,
        REJECTED
    }

    public enum CustomerSegment {
        PERSONAL,
        SOLE_TRADER,
        SMALL_BUSINESS
    }

    public record PostalAddress(
            String line1,
            String line2,
            String city,
            String region,
            String postalCode,
            String countryCode) {
        public PostalAddress {
            line1 = requiredText(line1, 120, "Address line 1");
            line2 = optionalText(line2, 120, "Address line 2");
            city = requiredText(city, 80, "City");
            region = optionalText(region, 80, "Region");
            postalCode = requiredText(postalCode, 20, "Postal code");
            countryCode = requiredText(countryCode, 2, "Country code").toUpperCase(Locale.ROOT);
            if (!countryCode.matches("[A-Z]{2}")) {
                throw new IllegalArgumentException("Country code must be ISO alpha-2");
            }
        }
    }

    public record CustomerProfile(
            UUID customerId,
            String legalName,
            String preferredName,
            String email,
            String phone,
            PostalAddress address,
            VerificationStatus verificationStatus,
            CustomerSegment segment,
            Instant createdAt,
            Instant updatedAt,
            long version) {
        public CustomerProfile {
            Objects.requireNonNull(customerId, "Customer identifier is required");
            legalName = requiredText(legalName, 160, "Legal name");
            preferredName = optionalText(preferredName, 80, "Preferred name");
            email = normalizeEmail(email);
            phone = normalizePhone(phone);
            Objects.requireNonNull(address, "Postal address is required");
            Objects.requireNonNull(verificationStatus, "Verification status is required");
            Objects.requireNonNull(segment, "Customer segment is required");
            Objects.requireNonNull(createdAt, "Created timestamp is required");
            Objects.requireNonNull(updatedAt, "Updated timestamp is required");
            if (version < 1) {
                throw new IllegalArgumentException("Profile version must be positive");
            }
        }
    }

    public record ProfileChange(
            UUID customerId,
            long previousVersion,
            long newVersion,
            String changedField,
            String changedBy,
            Instant changedAt) {}

    public record ProfileUpdate(
            String preferredName,
            String email,
            String phone,
            PostalAddress address,
            Long expectedVersion) {}

    private static final Pattern EMAIL_PATTERN =
            Pattern.compile("^[^\\s@]+@[^\\s@]+\\.[^\\s@]+$");
    private static final Pattern PHONE_PATTERN =
            Pattern.compile("^\\+[1-9][0-9]{7,14}$");

    private final Map<UUID, CustomerProfile> profiles = new HashMap<>();
    private final Map<UUID, List<ProfileChange>> history = new HashMap<>();

    public synchronized CustomerProfile create(
            UUID customerId,
            String legalName,
            String email,
            String phone,
            PostalAddress address,
            CustomerSegment segment,
            Instant now) {
        Objects.requireNonNull(now, "Creation time is required");
        if (customerId == null) {
            throw new IllegalArgumentException("Customer identifier is required");
        }
        if (profiles.containsKey(customerId)) {
            throw new IllegalStateException("A profile already exists for this customer");
        }
        CustomerProfile profile = new CustomerProfile(
                customerId,
                legalName,
                "",
                email,
                phone,
                address,
                VerificationStatus.NOT_STARTED,
                segment,
                now,
                now,
                1);
        profiles.put(customerId, profile);
        history.put(customerId, new ArrayList<>());
        recordChange(profile, "PROFILE_CREATED", "system", now, 0);
        return profile;
    }

    public synchronized CustomerProfile get(UUID customerId) {
        CustomerProfile profile = profiles.get(customerId);
        if (profile == null) {
            throw new IllegalArgumentException("Customer profile does not exist");
        }
        return profile;
    }

    public synchronized CustomerProfile update(
            UUID customerId,
            ProfileUpdate update,
            String changedBy,
            Instant now) {
        Objects.requireNonNull(update, "Profile update is required");
        Objects.requireNonNull(now, "Update time is required");
        String actor = requiredText(changedBy, 120, "Changed by");
        CustomerProfile current = get(customerId);
        if (update.expectedVersion() == null || update.expectedVersion() != current.version()) {
            throw new IllegalStateException("Profile version conflict; reload before retrying");
        }
        String preferredName = update.preferredName() == null
                ? current.preferredName()
                : optionalText(update.preferredName(), 80, "Preferred name");
        String email = update.email() == null ? current.email() : normalizeEmail(update.email());
        String phone = update.phone() == null ? current.phone() : normalizePhone(update.phone());
        PostalAddress address = update.address() == null ? current.address() : update.address();
        CustomerProfile updated = new CustomerProfile(
                current.customerId(),
                current.legalName(),
                preferredName,
                email,
                phone,
                address,
                current.verificationStatus(),
                current.segment(),
                current.createdAt(),
                now,
                Math.addExact(current.version(), 1));
        profiles.put(customerId, updated);
        recordFieldChanges(current, updated, actor, now);
        return updated;
    }

    public synchronized CustomerProfile updateVerification(
            UUID customerId,
            VerificationStatus status,
            String reviewer,
            Instant now) {
        Objects.requireNonNull(status, "Verification status is required");
        CustomerProfile current = get(customerId);
        if (!canTransitionVerification(current.verificationStatus(), status)) {
            throw new IllegalStateException("Unsupported verification state transition");
        }
        CustomerProfile updated = new CustomerProfile(
                current.customerId(),
                current.legalName(),
                current.preferredName(),
                current.email(),
                current.phone(),
                current.address(),
                status,
                current.segment(),
                current.createdAt(),
                now,
                Math.addExact(current.version(), 1));
        profiles.put(customerId, updated);
        recordChange(updated, "VERIFICATION_STATUS", requiredText(reviewer, 120, "Reviewer"), now, current.version());
        return updated;
    }

    public synchronized List<ProfileChange> history(UUID customerId) {
        get(customerId);
        return history.get(customerId).stream()
                .sorted(Comparator.comparing(ProfileChange::changedAt).reversed())
                .toList();
    }

    public synchronized List<CustomerProfile> searchByEmailPrefix(String prefix, int limit) {
        String normalized = prefix == null ? "" : prefix.strip().toLowerCase(Locale.ROOT);
        if (normalized.length() < 3) {
            throw new IllegalArgumentException("Search prefix must contain at least three characters");
        }
        if (limit < 1 || limit > 100) {
            throw new IllegalArgumentException("Search limit must be between 1 and 100");
        }
        return profiles.values().stream()
                .filter(profile -> profile.email().toLowerCase(Locale.ROOT).startsWith(normalized))
                .sorted(Comparator.comparing(CustomerProfile::legalName))
                .limit(limit)
                .toList();
    }

    public synchronized Map<VerificationStatus, Long> verificationCounts() {
        Map<VerificationStatus, Long> counts = new HashMap<>();
        for (CustomerProfile profile : profiles.values()) {
            counts.merge(profile.verificationStatus(), 1L, Long::sum);
        }
        return Map.copyOf(counts);
    }

    private void recordFieldChanges(
            CustomerProfile previous,
            CustomerProfile updated,
            String actor,
            Instant now) {
        if (!previous.preferredName().equals(updated.preferredName())) {
            recordChange(updated, "PREFERRED_NAME", actor, now, previous.version());
        }
        if (!previous.email().equals(updated.email())) {
            recordChange(updated, "EMAIL", actor, now, previous.version());
        }
        if (!previous.phone().equals(updated.phone())) {
            recordChange(updated, "PHONE", actor, now, previous.version());
        }
        if (!previous.address().equals(updated.address())) {
            recordChange(updated, "ADDRESS", actor, now, previous.version());
        }
    }

    private void recordChange(
            CustomerProfile profile,
            String field,
            String actor,
            Instant now,
            long previousVersion) {
        history.get(profile.customerId()).add(new ProfileChange(
                profile.customerId(),
                previousVersion,
                profile.version(),
                field,
                actor,
                now));
    }

    private static boolean canTransitionVerification(
            VerificationStatus current,
            VerificationStatus next) {
        return switch (current) {
            case NOT_STARTED -> next == VerificationStatus.PENDING;
            case PENDING -> next == VerificationStatus.VERIFIED
                    || next == VerificationStatus.REVIEW_REQUIRED
                    || next == VerificationStatus.REJECTED;
            case REVIEW_REQUIRED -> next == VerificationStatus.PENDING
                    || next == VerificationStatus.VERIFIED
                    || next == VerificationStatus.REJECTED;
            case VERIFIED -> next == VerificationStatus.REVIEW_REQUIRED;
            case REJECTED -> next == VerificationStatus.PENDING;
        };
    }

    private static String normalizeEmail(String value) {
        String email = requiredText(value, 254, "Email").toLowerCase(Locale.ROOT);
        if (!EMAIL_PATTERN.matcher(email).matches()) {
            throw new IllegalArgumentException("Email address is invalid");
        }
        return email;
    }

    private static String normalizePhone(String value) {
        String phone = requiredText(value, 16, "Phone number");
        if (!PHONE_PATTERN.matcher(phone).matches()) {
            throw new IllegalArgumentException("Phone number must use international E.164 format");
        }
        return phone;
    }

    private static String requiredText(String value, int maximumLength, String label) {
        String normalized = value == null ? "" : value.strip();
        if (normalized.isEmpty() || normalized.length() > maximumLength) {
            throw new IllegalArgumentException(label + " must contain 1-" + maximumLength + " characters");
        }
        return normalized;
    }

    private static String optionalText(String value, int maximumLength, String label) {
        String normalized = value == null ? "" : value.strip();
        if (normalized.length() > maximumLength) {
            throw new IllegalArgumentException(label + " exceeds " + maximumLength + " characters");
        }
        return normalized;
    }
}
