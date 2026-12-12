val requiredSteps = setOf("arrival-confirmed", "inspection-recorded")
val completedSteps = System.getenv("COMPLETED_STEPS").orEmpty().split(',')
val workOrder = System.getenv("WORK_ORDER").orEmpty()
require(workOrder.isNotBlank()) { "A work-order reference is required" }
check(completedSteps.containsAll(requiredSteps)) { "A stop cannot be closed until its assigned technician has acknowledged the work order and recorded a completion code." }
println("Ready to advance Field Service Dispatch: $workOrder")
