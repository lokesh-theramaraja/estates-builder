package com.meridian.android

data class WorkItem(val reference: String, val acknowledged: Boolean, val completedSteps: Set<String>)

fun WorkItem.canClose(requiredSteps: Set<String>): Boolean =
    reference.isNotBlank() && acknowledged && completedSteps.containsAll(requiredSteps)
