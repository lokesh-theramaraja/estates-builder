resource "example_queue" "workflow_events" {
  name       = "regional_event_ingestion-events"
  encrypted  = true
  retention_days = 7
  tags = {
    owner       = "platform-operations"
    application = "regional_event_ingestion"
    data_class  = "internal"
  }
}
