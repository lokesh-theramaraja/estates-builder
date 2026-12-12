#import <Foundation/Foundation.h>
@interface VisitCheckIn : NSObject
@property(nonatomic, copy) NSString *appointmentReference;
- (BOOL)canCheckInAt:(NSDate *)arrival consentRecorded:(BOOL)consent;
@end
