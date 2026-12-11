package identity

import (
	"errors"
	"sort"
	"sync"
	"time"
)

type AuditEvent struct {
	ID        uint64    `json:"id"`
	Subject   string    `json:"subject,omitempty"`
	SessionID string    `json:"sessionId,omitempty"`
	EventType string    `json:"eventType"`
	Outcome   string    `json:"outcome,omitempty"`
	Reason    string    `json:"reason"`
	OccurredAt time.Time `json:"occurredAt"`
}

type AuditLog struct {
	mu       sync.RWMutex
	capacity int
	nextID   uint64
	events   []AuditEvent
}

func NewAuditLog(capacity int) *AuditLog {
	if capacity < 1 {
		capacity = 1
	}
	return &AuditLog{
		capacity: capacity,
		events: make([]AuditEvent, 0, capacity),
		nextID: 1,
	}
}

func (log *AuditLog) Append(event AuditEvent) error {
	if event.EventType == "" || event.Reason == "" {
		return errors.New("audit event type and reason are required")
	}
	if event.OccurredAt.IsZero() {
		return errors.New("audit event timestamp is required")
	}
	log.mu.Lock()
	defer log.mu.Unlock()
	event.ID = log.nextID
	log.nextID++
	if len(log.events) == log.capacity {
		copy(log.events, log.events[1:])
		log.events[len(log.events)-1] = event
		return nil
	}
	log.events = append(log.events, event)
	return nil
}

func (log *AuditLog) List(subject string, limit int) []AuditEvent {
	log.mu.RLock()
	defer log.mu.RUnlock()
	if limit <= 0 || limit > len(log.events) {
		limit = len(log.events)
	}
	result := make([]AuditEvent, 0, limit)
	for index := len(log.events) - 1; index >= 0 && len(result) < limit; index-- {
		event := log.events[index]
		if subject != "" && event.Subject != subject {
			continue
		}
		result = append(result, event)
	}
	sort.Slice(result, func(i, j int) bool {
		return result[i].ID > result[j].ID
	})
	return result
}

func (log *AuditLog) Since(afterID uint64, subject string) []AuditEvent {
	log.mu.RLock()
	defer log.mu.RUnlock()
	result := make([]AuditEvent, 0)
	for _, event := range log.events {
		if event.ID <= afterID {
			continue
		}
		if subject != "" && event.Subject != subject {
			continue
		}
		result = append(result, event)
	}
	return result
}

func (log *AuditLog) Prune(before time.Time) int {
	log.mu.Lock()
	defer log.mu.Unlock()
	kept := log.events[:0]
	removed := 0
	for _, event := range log.events {
		if event.OccurredAt.Before(before) {
			removed++
			continue
		}
		kept = append(kept, event)
	}
	log.events = kept
	return removed
}

func (log *AuditLog) Count() int {
	log.mu.RLock()
	defer log.mu.RUnlock()
	return len(log.events)
}
