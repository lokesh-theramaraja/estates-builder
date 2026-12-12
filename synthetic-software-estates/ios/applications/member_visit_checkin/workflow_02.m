#import "VisitCheckIn.h"
@implementation VisitCheckIn
- (BOOL)canCheckInAt:(NSDate *)arrival consentRecorded:(BOOL)consent {
    return self.appointmentReference.length > 0 && arrival != nil && consent;
}
@end
