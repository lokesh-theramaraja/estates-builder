trigger WorkItemAudit on Case (before insert, before update) {
    for (Case item : Trigger.new) {
        if (String.isBlank(item.Subject)) {
            item.addError('A case subject is required for routing.');
        }
    }
}
