package identity

import (
	"errors"
	"fmt"
	"sort"
	"strings"
	"time"
)

type Resource string
type Action string

const (
	ResourceAccounts    Resource = "accounts"
	ResourcePayments    Resource = "payments"
	ResourceLoans       Resource = "loans"
	ResourceProfile     Resource = "profile"
	ResourceStaffCases  Resource = "staff-cases"
	ResourceAuditEvents Resource = "audit-events"
)

const (
	ActionRead    Action = "read"
	ActionCreate  Action = "create"
	ActionUpdate  Action = "update"
	ActionApprove Action = "approve"
	ActionExport  Action = "export"
)

type Permission struct {
	Resource Resource `json:"resource"`
	Action   Action   `json:"action"`
}

type AccessDecision struct {
	Allowed    bool       `json:"allowed"`
	Subject    string     `json:"subject"`
	Resource   Resource   `json:"resource"`
	Action     Action     `json:"action"`
	MatchedRole string    `json:"matchedRole,omitempty"`
	Reason     string     `json:"reason"`
	EvaluatedAt time.Time `json:"evaluatedAt"`
}

type RolePolicy struct {
	Role        string       `json:"role"`
	Permissions []Permission `json:"permissions"`
}

type PolicyEngine struct {
	policies map[string]map[Permission]struct{}
}

func NewPolicyEngine(policies []RolePolicy) (*PolicyEngine, error) {
	if len(policies) == 0 {
		return nil, errors.New("at least one role policy is required")
	}
	compiled := make(map[string]map[Permission]struct{}, len(policies))
	for _, policy := range policies {
		role := normalizeRole(policy.Role)
		if role == "" {
			return nil, errors.New("role names cannot be blank")
		}
		if _, exists := compiled[role]; exists {
			return nil, fmt.Errorf("duplicate role policy %q", role)
		}
		permissions := make(map[Permission]struct{}, len(policy.Permissions))
		for _, permission := range policy.Permissions {
			if !validResource(permission.Resource) || !validAction(permission.Action) {
				return nil, fmt.Errorf("unsupported permission %q:%q", permission.Resource, permission.Action)
			}
			permissions[permission] = struct{}{}
		}
		compiled[role] = permissions
	}
	return &PolicyEngine{policies: compiled}, nil
}

func DefaultBankingPolicy() *PolicyEngine {
	policies, _ := NewPolicyEngine([]RolePolicy{
		{
			Role: "customer",
			Permissions: []Permission{
				{Resource: ResourceAccounts, Action: ActionRead},
				{Resource: ResourcePayments, Action: ActionRead},
				{Resource: ResourcePayments, Action: ActionCreate},
				{Resource: ResourceLoans, Action: ActionRead},
				{Resource: ResourceLoans, Action: ActionCreate},
				{Resource: ResourceProfile, Action: ActionRead},
				{Resource: ResourceProfile, Action: ActionUpdate},
			},
		},
		{
			Role: "support",
			Permissions: []Permission{
				{Resource: ResourceAccounts, Action: ActionRead},
				{Resource: ResourcePayments, Action: ActionRead},
				{Resource: ResourceLoans, Action: ActionRead},
				{Resource: ResourceProfile, Action: ActionRead},
				{Resource: ResourceStaffCases, Action: ActionRead},
			},
		},
		{
			Role: "underwriter",
			Permissions: []Permission{
				{Resource: ResourceLoans, Action: ActionRead},
				{Resource: ResourceLoans, Action: ActionApprove},
				{Resource: ResourceStaffCases, Action: ActionRead},
				{Resource: ResourceStaffCases, Action: ActionUpdate},
			},
		},
		{
			Role: "auditor",
			Permissions: []Permission{
				{Resource: ResourceAccounts, Action: ActionRead},
				{Resource: ResourcePayments, Action: ActionRead},
				{Resource: ResourceLoans, Action: ActionRead},
				{Resource: ResourceAuditEvents, Action: ActionRead},
				{Resource: ResourceAuditEvents, Action: ActionExport},
			},
		},
		{
			Role: "security-admin",
			Permissions: []Permission{
				{Resource: ResourceAccounts, Action: ActionRead},
				{Resource: ResourcePayments, Action: ActionRead},
				{Resource: ResourceLoans, Action: ActionRead},
				{Resource: ResourceStaffCases, Action: ActionRead},
				{Resource: ResourceAuditEvents, Action: ActionRead},
				{Resource: ResourceAuditEvents, Action: ActionExport},
			},
		},
	})
	return policies
}

func (engine *PolicyEngine) Authorize(
	claims Claims,
	resource Resource,
	action Action,
	now time.Time,
) AccessDecision {
	decision := AccessDecision{
		Subject: claims.Subject,
		Resource: resource,
		Action: action,
		EvaluatedAt: now,
	}
	if claims.Subject == "" {
		decision.Reason = "SUBJECT_REQUIRED"
		return decision
	}
	if !validResource(resource) || !validAction(action) {
		decision.Reason = "UNKNOWN_PERMISSION"
		return decision
	}
	for _, claimRole := range claims.Roles {
		role := normalizeRole(claimRole)
		permissions, exists := engine.policies[role]
		if !exists {
			continue
		}
		if _, allowed := permissions[Permission{Resource: resource, Action: action}]; allowed {
			decision.Allowed = true
			decision.MatchedRole = role
			decision.Reason = "ROLE_PERMISSION"
			return decision
		}
	}
	decision.Reason = "NO_MATCHING_PERMISSION"
	return decision
}

func (engine *PolicyEngine) Roles() []string {
	roles := make([]string, 0, len(engine.policies))
	for role := range engine.policies {
		roles = append(roles, role)
	}
	sort.Strings(roles)
	return roles
}

func (engine *PolicyEngine) Permissions(role string) []Permission {
	permissions := engine.policies[normalizeRole(role)]
	result := make([]Permission, 0, len(permissions))
	for permission := range permissions {
		result = append(result, permission)
	}
	sort.Slice(result, func(i, j int) bool {
		if result[i].Resource != result[j].Resource {
			return result[i].Resource < result[j].Resource
		}
		return result[i].Action < result[j].Action
	})
	return result
}

func NormalizeRoles(roles []string) ([]string, error) {
	if len(roles) == 0 {
		return nil, errors.New("at least one role is required")
	}
	result := make([]string, 0, len(roles))
	seen := make(map[string]struct{}, len(roles))
	for _, item := range roles {
		role := normalizeRole(item)
		if role == "" {
			return nil, errors.New("role cannot be blank")
		}
		if len(role) > 40 {
			return nil, errors.New("role exceeds the 40 character limit")
		}
		for _, character := range role {
			if !(character >= 'a' && character <= 'z') &&
				!(character >= '0' && character <= '9') &&
				character != '-' {
				return nil, errors.New("roles can contain lowercase letters, digits, and hyphens")
			}
		}
		if _, duplicate := seen[role]; duplicate {
			continue
		}
		seen[role] = struct{}{}
		result = append(result, role)
	}
	sort.Strings(result)
	return result, nil
}

func normalizeRole(role string) string {
	return strings.ToLower(strings.TrimSpace(role))
}

func validResource(resource Resource) bool {
	switch resource {
	case ResourceAccounts, ResourcePayments, ResourceLoans, ResourceProfile,
		ResourceStaffCases, ResourceAuditEvents:
		return true
	default:
		return false
	}
}

func validAction(action Action) bool {
	switch action {
	case ActionRead, ActionCreate, ActionUpdate, ActionApprove, ActionExport:
		return true
	default:
		return false
	}
}
