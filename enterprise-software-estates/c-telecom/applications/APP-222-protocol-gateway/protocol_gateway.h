#ifndef PROTOCOL_GATEWAY_H
#define PROTOCOL_GATEWAY_H
#define ROUTE_ACCEPT 0
#define ROUTE_REJECT 1
#define ROUTE_TOO_LARGE 2
#define ROUTE_NO_DESTINATION 3
typedef struct {
    unsigned destination;
    unsigned payload_length;
} GatewayMessage;
int route_message(const GatewayMessage *message);
#endif
