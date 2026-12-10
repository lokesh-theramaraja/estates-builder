use strict;
use warnings;

sub provision {
    my ($service_id, $device_id) = @_;
    die "service and device required\n" unless $service_id && $device_id;
    return "PROVISIONED";
}
print provision('SVC-100', 'DEV-100'), "\n";
