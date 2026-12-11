export default function DeliveryCalendar({ slots = [] }) {
  const orderedSlots = [...slots].sort((a, b) => a.start.localeCompare(b.start));
  return (
    <section aria-labelledby="delivery-calendar-title">
      <h2 id="delivery-calendar-title">Delivery appointments</h2>
      <ul>
        {orderedSlots.map((slot) => (
          <li key={slot.slotId}>
            <strong>{slot.start}</strong> — {slot.supplierName} at {slot.dock}
            <span> ({slot.status})</span>
          </li>
        ))}
      </ul>
    </section>
  );
}
