package identity

import (
	"bufio"
	"bytes"
	"encoding/json"
	"os"
	"strings"
	"testing"
	"time"
)

type tokenScenario struct {
	ScenarioID        string   `json:"scenarioId"`
	Subject           string   `json:"subject"`
	Roles             []string `json:"roles"`
	IssuedAtUnix      int64    `json:"issuedAtUnix"`
	VerifyAfterSecond int64    `json:"verifyAfterSeconds"`
	VerificationMode  string   `json:"verificationMode"`
	ExpectedOutcome   string   `json:"expectedOutcome"`
	ExpectedReason    string   `json:"expectedReason"`
	Channel           string   `json:"channel"`
	PolicyRegion      string   `json:"policyRegion"`
	AuthenticationStrength string `json:"authenticationStrength"`
	SessionPurpose    string   `json:"sessionPurpose"`
	Issuer            string   `json:"issuer"`
}

func TestTokenScenarioCorpusCoversIssueAndVerificationBoundaries(t *testing.T) {
	file, err := os.Open("../../testdata/token_scenarios.jsonl")
	if err != nil {
		t.Fatal(err)
	}
	defer file.Close()

	key := bytes.Repeat([]byte{0x41}, 32)
	wrongKey := bytes.Repeat([]byte{0x42}, 32)
	scanner := bufio.NewScanner(file)
	scanner.Buffer(make([]byte, 4096), 16*1024)
	seen := make(map[string]bool)
	count, valid, rejected := 0, 0, 0

	for scanner.Scan() {
		var row tokenScenario
		if err := json.Unmarshal(scanner.Bytes(), &row); err != nil {
			t.Fatalf("row %d is invalid JSON: %v", count+1, err)
		}
		if !strings.HasPrefix(row.ScenarioID, "IAM-") || seen[row.ScenarioID] {
			t.Fatalf("row %d has a missing or duplicate scenario identifier", count+1)
		}
		seen[row.ScenarioID] = true
		if row.Channel == "" || len(row.PolicyRegion) != 2 || len(row.Roles) == 0 ||
			row.AuthenticationStrength == "" || row.SessionPurpose == "" || row.Issuer == "" {
			t.Fatalf("%s is missing business context", row.ScenarioID)
		}

		issuedAt := time.Unix(row.IssuedAtUnix, 0).UTC()
		if row.ExpectedOutcome == "ISSUE_REJECTED" {
			_, issueErr := Issue(row.Subject, row.Roles, key, issuedAt)
			if issueErr == nil || !strings.Contains(issueErr.Error(), row.ExpectedReason) {
				t.Fatalf("%s: expected issue error containing %q, got %v",
					row.ScenarioID, row.ExpectedReason, issueErr)
			}
			rejected++
			count++
			continue
		}

		token, issueErr := Issue(row.Subject, row.Roles, key, issuedAt)
		if issueErr != nil {
			t.Fatalf("%s: valid issue failed: %v", row.ScenarioID, issueErr)
		}
		verifyKey := key
		if row.VerificationMode == "WRONG_KEY" {
			verifyKey = wrongKey
		}
		if row.VerificationMode == "TAMPERED" {
			parts := strings.Split(token, ".")
			replacement := "AA"
			if strings.HasPrefix(parts[2], replacement) {
				replacement = "BB"
			}
			parts[2] = replacement + parts[2][2:]
			token = strings.Join(parts, ".")
		}
		claims, verifyErr := Verify(token, verifyKey,
			issuedAt.Add(time.Duration(row.VerifyAfterSecond)*time.Second))
		switch row.ExpectedOutcome {
		case "VERIFIED":
			if verifyErr != nil {
				t.Fatalf("%s: expected valid token, got %v", row.ScenarioID, verifyErr)
			}
			if claims.Subject != row.Subject || len(claims.Roles) != len(row.Roles) {
				t.Fatalf("%s: claims do not match issued identity", row.ScenarioID)
			}
			for index := range row.Roles {
				if claims.Roles[index] != row.Roles[index] {
					t.Fatalf("%s: role ordering changed", row.ScenarioID)
				}
			}
			valid++
		case "EXPIRED":
			if verifyErr == nil || !strings.Contains(verifyErr.Error(), row.ExpectedReason) {
				t.Fatalf("%s: expected expiry, got %v", row.ScenarioID, verifyErr)
			}
			rejected++
		case "SIGNATURE_REJECTED":
			if verifyErr == nil || !strings.Contains(verifyErr.Error(), row.ExpectedReason) {
				t.Fatalf("%s: expected signature rejection, got %v", row.ScenarioID, verifyErr)
			}
			rejected++
		default:
			t.Fatalf("%s: unsupported expected outcome %q", row.ScenarioID, row.ExpectedOutcome)
		}
		count++
	}
	if err := scanner.Err(); err != nil {
		t.Fatal(err)
	}
	if count < 2_500 || valid < 1_500 || rejected < 100 || len(seen) != count {
		t.Fatalf("corpus coverage too small or duplicated: total=%d valid=%d rejected=%d", count, valid, rejected)
	}
}
