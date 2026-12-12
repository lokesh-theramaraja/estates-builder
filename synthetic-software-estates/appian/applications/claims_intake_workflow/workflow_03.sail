a!localVariables(
  local!reference: ri!reference,
  a!sectionLayout(
    label: "Claims Intake Workflow",
    contents: {
      a!textField(label: "Reference", value: local!reference, saveInto: ri!reference, required: true),
      a!richTextDisplayField(value: "High-severity claims are routed to a licensed adjuster and cannot enter assessment with missing loss date or policy reference.")
    }
  )
)
