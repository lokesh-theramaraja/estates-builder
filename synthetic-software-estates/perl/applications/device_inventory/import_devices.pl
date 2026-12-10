use strict;
use warnings;
use lib '.';
use Relay::Device;

my $serial = shift @ARGV or die "serial required\n";
my $device = { serial => $serial };
die "invalid device serial\n" unless Relay::Device::validate($device);
print "Device $serial accepted\n";
