public with sharing class WorkflowEligibility {
    public static Boolean mayAdvance(String reference, String status) {
        return String.isNotBlank(reference) && status == 'READY';
    }
}
