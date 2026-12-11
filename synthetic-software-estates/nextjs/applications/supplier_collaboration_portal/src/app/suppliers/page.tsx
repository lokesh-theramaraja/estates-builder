type Supplier = {
  supplierId: string;
  legalName: string;
  status: "ACTIVE" | "SUSPENDED";
  nextDeliveryDate: string;
  openInvoiceCases: number;
};

const suppliers: Supplier[] = [
  { supplierId: "SUP-1042", legalName: "Northstar Components", status: "ACTIVE", nextDeliveryDate: "2026-11-18", openInvoiceCases: 2 },
  { supplierId: "SUP-2088", legalName: "Harbor Packaging", status: "ACTIVE", nextDeliveryDate: "2026-11-19", openInvoiceCases: 0 },
  { supplierId: "SUP-3091", legalName: "Summit Freight", status: "SUSPENDED", nextDeliveryDate: "2026-11-21", openInvoiceCases: 1 },
];

export default function SupplierDirectory() {
  return (
    <main>
      <h1>Supplier collaboration</h1>
      <p>Delivery commitments and invoice cases requiring supplier action.</p>
      <table>
        <thead>
          <tr><th>Supplier</th><th>Status</th><th>Next delivery</th><th>Open invoice cases</th></tr>
        </thead>
        <tbody>
          {suppliers.map((supplier) => (
            <tr key={supplier.supplierId}>
              <td>{supplier.legalName}</td>
              <td>{supplier.status}</td>
              <td>{supplier.nextDeliveryDate}</td>
              <td>{supplier.openInvoiceCases}</td>
            </tr>
          ))}
        </tbody>
      </table>
    </main>
  );
}
