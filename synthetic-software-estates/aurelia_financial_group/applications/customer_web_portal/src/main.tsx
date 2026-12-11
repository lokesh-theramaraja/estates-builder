import React from "react";
import { createRoot } from "react-dom/client";
import { App } from "./App";

const rootElement = document.getElementById("root");
if (!rootElement) throw new Error("Portal root element is missing");
const session = window.aureliaSession;
if (!session?.accessToken || !session.customerId) throw new Error("Authenticated session is required");
createRoot(rootElement).render(
  <App accessToken={session.accessToken} customerId={session.customerId} />,
);

declare global {
  interface Window {
    aureliaSession?: { accessToken: string; customerId: string };
  }
}
