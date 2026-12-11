package main

import (
	"encoding/json"
	"errors"
	"log"
	"net/http"
	"os"
	"strings"
	"time"

	identity "example.com/aurelia/identity-access/internal/identity"
)

type verificationResponse struct {
	Subject string   `json:"sub"`
	Roles   []string `json:"roles"`
}

func verificationHandler(key []byte) http.HandlerFunc {
	return func(w http.ResponseWriter, r *http.Request) {
		if r.Method != http.MethodPost {
			http.Error(w, "method not allowed", http.StatusMethodNotAllowed)
			return
		}
		token := strings.TrimSpace(strings.TrimPrefix(r.Header.Get("Authorization"), "Bearer "))
		if token == "" || token == r.Header.Get("Authorization") {
			http.Error(w, "bearer token required", http.StatusUnauthorized)
			return
		}
		claims, err := identity.Verify(token, key, time.Now())
		if err != nil {
			http.Error(w, "invalid or expired token", http.StatusUnauthorized)
			return
		}
		w.Header().Set("Content-Type", "application/json")
		if err := json.NewEncoder(w).Encode(verificationResponse{Subject: claims.Subject, Roles: claims.Roles}); err != nil {
			log.Printf("write verification response: %v", err)
		}
	}
}

func signingKey() ([]byte, error) {
	value := os.Getenv("AURELIA_TOKEN_HMAC_KEY")
	if len(value) < 32 {
		return nil, errors.New("AURELIA_TOKEN_HMAC_KEY must contain at least 32 characters")
	}
	return []byte(value), nil
}

func main() {
	key, err := signingKey()
	if err != nil {
		log.Fatal(err)
	}
	mux := http.NewServeMux()
	mux.HandleFunc("/internal/v1/tokens/verify", verificationHandler(key))
	address := os.Getenv("LISTEN_ADDR")
	if address == "" {
		address = ":8081"
	}
	server := &http.Server{
		Addr:              address,
		Handler:           mux,
		ReadHeaderTimeout: 5 * time.Second,
		ReadTimeout:       10 * time.Second,
		WriteTimeout:      10 * time.Second,
		IdleTimeout:       60 * time.Second,
	}
	log.Fatal(server.ListenAndServe())
}
