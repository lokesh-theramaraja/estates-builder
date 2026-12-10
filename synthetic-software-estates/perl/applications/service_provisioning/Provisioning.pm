package Relay::Provisioning;

use strict;
use warnings;

sub provision {
    my ($service_id, $device_id) = @_;
    die "service and device required\n" unless $service_id && $device_id;
    die "invalid service identifier\n" unless $service_id =~ /\ASVC-[A-Z0-9-]+\z/;
    die "invalid device identifier\n" unless $device_id =~ /\ADEV-[A-Z0-9-]+\z/;

    return {
        service_id => $service_id,
        device_id  => $device_id,
        status     => 'PROVISIONED',
    };
}

1;
