package com.meridian.accounts.repository;

import com.meridian.accounts.domain.Account;
import java.util.Optional;
import java.util.UUID;

public interface AccountRepository {
    Account save(Account account);
    Optional<Account> findById(UUID id);
}
