import Foundation

struct VisitCheckIn {
    let appointmentReference: String
    let consentRecorded: Bool
    func canCheckIn(arrival: Date, opensAt: Date, closesAt: Date) -> Bool {
        !appointmentReference.isEmpty && consentRecorded && (opensAt...closesAt).contains(arrival)
    }
}
