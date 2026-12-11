package identity

import (
	"errors"
	"sort"
	"sync"
	"time"
)

var ErrAttemptBlocked = errors.New("subject is temporarily rate limited")

type AttemptPolicy struct {
	MaxAttempts int
	Window      time.Duration
	Cooldown    time.Duration
}

type AttemptState struct {
	Subject       string    `json:"subject"`
	AttemptCount  int       `json:"attemptCount"`
	WindowStarted time.Time `json:"windowStarted"`
	BlockedUntil  time.Time `json:"blockedUntil,omitempty"`
	LastAttemptAt time.Time `json:"lastAttemptAt"`
}

type AttemptLimiter struct {
	mu     sync.Mutex
	policy AttemptPolicy
	states map[string]AttemptState
}

func NewAttemptLimiter(policy AttemptPolicy) (*AttemptLimiter, error) {
	if policy.MaxAttempts < 1 || policy.MaxAttempts > 100 {
		return nil, errors.New("max attempts must be between 1 and 100")
	}
	if policy.Window <= 0 || policy.Window > 24*time.Hour {
		return nil, errors.New("attempt window must be positive and no longer than 24 hours")
	}
	if policy.Cooldown < 0 || policy.Cooldown > 7*24*time.Hour {
		return nil, errors.New("cooldown must be between zero and seven days")
	}
	return &AttemptLimiter{policy: policy, states: make(map[string]AttemptState)}, nil
}

func (limiter *AttemptLimiter) Allow(subject string, now time.Time) bool {
	if subject == "" {
		return false
	}
	limiter.mu.Lock()
	defer limiter.mu.Unlock()
	state, exists := limiter.states[subject]
	if !exists {
		return true
	}
	if state.BlockedUntil.After(now) {
		return false
	}
	if now.Sub(state.WindowStarted) >= limiter.policy.Window {
		delete(limiter.states, subject)
	}
	return true
}

func (limiter *AttemptLimiter) RecordFailure(subject string, now time.Time) (AttemptState, error) {
	if subject == "" {
		return AttemptState{}, errors.New("subject key is required")
	}
	limiter.mu.Lock()
	defer limiter.mu.Unlock()
	state, exists := limiter.states[subject]
	if exists && state.BlockedUntil.After(now) {
		return cloneAttemptState(state), ErrAttemptBlocked
	}
	if !exists || now.Sub(state.WindowStarted) >= limiter.policy.Window {
		state = AttemptState{
			Subject: subject,
			WindowStarted: now,
			LastAttemptAt: now,
		}
	}
	state.AttemptCount++
	state.LastAttemptAt = now
	if state.AttemptCount >= limiter.policy.MaxAttempts {
		state.BlockedUntil = now.Add(limiter.policy.Cooldown)
	}
	limiter.states[subject] = state
	return cloneAttemptState(state), nil
}

func (limiter *AttemptLimiter) RecordSuccess(subject string) {
	limiter.mu.Lock()
	defer limiter.mu.Unlock()
	delete(limiter.states, subject)
}

func (limiter *AttemptLimiter) RetryAfter(subject string, now time.Time) time.Duration {
	limiter.mu.Lock()
	defer limiter.mu.Unlock()
	state, exists := limiter.states[subject]
	if !exists || !state.BlockedUntil.After(now) {
		return 0
	}
	return state.BlockedUntil.Sub(now)
}

func (limiter *AttemptLimiter) Snapshot() []AttemptState {
	limiter.mu.Lock()
	defer limiter.mu.Unlock()
	result := make([]AttemptState, 0, len(limiter.states))
	for _, state := range limiter.states {
		result = append(result, cloneAttemptState(state))
	}
	sort.Slice(result, func(i, j int) bool {
		return result[i].Subject < result[j].Subject
	})
	return result
}

func (limiter *AttemptLimiter) Prune(before time.Time) int {
	limiter.mu.Lock()
	defer limiter.mu.Unlock()
	removed := 0
	for subject, state := range limiter.states {
		if state.LastAttemptAt.Before(before) && !state.BlockedUntil.After(before) {
			delete(limiter.states, subject)
			removed++
		}
	}
	return removed
}

func cloneAttemptState(state AttemptState) AttemptState {
	return state
}
