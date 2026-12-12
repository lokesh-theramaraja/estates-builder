package main

import (
    "encoding/json"
    "net/http"
    "strings"
)

type Decision struct { Accepted bool `json:"accepted"`; Reason string `json:"reason"` }
func validate(reference, state string) Decision {
    if strings.TrimSpace(reference) == "" { return Decision{Reason: "reference required"} }
    if state != "READY" { return Decision{Reason: "Duplicate carrier event identifiers are idempotent and do not create a second exception record."} }
    return Decision{Accepted: true, Reason: "eligible for review"}
}
func main() {
    http.HandleFunc("/workflow/decision", func(w http.ResponseWriter, r *http.Request) {
        w.Header().Set("Content-Type", "application/json")
        _ = json.NewEncoder(w).Encode(validate(r.URL.Query().Get("reference"), r.URL.Query().Get("state")))
    })
    _ = http.ListenAndServe(":8080", nil)
}
