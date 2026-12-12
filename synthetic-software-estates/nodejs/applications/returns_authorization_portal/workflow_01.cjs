const requiredFields = ["reference", "owner", "status"];
function validateWorkItem(item) {
  const missing = requiredFields.filter((field) => !String(item[field] ?? "").trim());
  if (missing.length) return { accepted: false, missing };
  return { accepted: item.status === "READY", missing: [] };
}
module.exports = { validateWorkItem };
