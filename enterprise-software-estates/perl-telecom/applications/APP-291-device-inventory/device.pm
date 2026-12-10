package Relay::Device;
use strict;
use warnings;

sub validate {
    my ($device) = @_;
    return 0 unless $device && $device->{serial};
    return 0 unless $device->{serial} =~ /\A[A-Z0-9-]{8,32}\z/;
    return 1;
}
1;
