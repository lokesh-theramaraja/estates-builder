import React from "react";

export default function WorkQueue({ items }) {
  const ready = items.filter((item) => item.reference?.trim() && item.state === "READY");
  return <section aria-label="Returns Authorization Portal">
    <h1>Returns Authorization Portal</h1>
    <ul>{ready.map((item) => <li key={item.reference}>{item.reference} — ready for review</li>)}</ul>
  </section>;
}
