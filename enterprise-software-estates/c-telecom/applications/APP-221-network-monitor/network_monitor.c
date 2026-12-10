#include "network_monitor.h"

int evaluate_alarm(const DeviceState *state) {
    if (!state) return ALARM_INVALID;
    if (state->packet_loss_pct > 5.0) return ALARM_PACKET_LOSS;
    if (state->latency_ms > 150) return ALARM_LATENCY;
    return ALARM_NONE;
}
