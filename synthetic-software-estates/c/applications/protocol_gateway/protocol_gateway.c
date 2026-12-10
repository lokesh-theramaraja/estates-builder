#include "protocol_gateway.h"

int route_message(const GatewayMessage *message) {
    if (!message || message->payload_length == 0) return ROUTE_REJECT;
    if (message->payload_length > 4096) return ROUTE_TOO_LARGE;
    if (message->destination == 0) return ROUTE_NO_DESTINATION;
    return ROUTE_ACCEPT;
}
