use strict;
use warnings;
use FindBin;
use lib $FindBin::Bin;
use Provisioning;

my $result = Relay::Provisioning::provision('SVC-100', 'DEV-100');
print "$result->{status}: $result->{service_id} on $result->{device_id}\n";
