#ifndef NETWORK_MONITOR_H
#define NETWORK_MONITOR_H
#define ALARM_NONE 0
#define ALARM_INVALID 1
#define ALARM_PACKET_LOSS 2
#define ALARM_LATENCY 3
typedef struct {
    double packet_loss_pct;
    unsigned latency_ms;
} DeviceState;
int evaluate_alarm(const DeviceState *state);
#endif
