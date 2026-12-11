VERSION 1.0 CLASS
BEGIN
  MultiUse = -1
END
Attribute VB_Name = "VarianceCase"
Option Explicit

Private mCaseKey As String
Private mState As String
Private mOrderedAmount As Currency
Private mInvoicedAmount As Currency
Private mOwner As String
Private mVersion As Long

Public Property Get CaseKey() As String
    CaseKey = mCaseKey
End Property

Public Property Let CaseKey(ByVal value As String)
    If Len(Trim$(value)) = 0 Then Err.Raise vbObjectError + 420, "VarianceCase", "Case key required"
    mCaseKey = UCase$(Trim$(value))
End Property

Public Property Get State() As String
    State = mState
End Property

Public Property Get VarianceAmount() As Currency
    VarianceAmount = mInvoicedAmount - mOrderedAmount
End Property

Public Sub Initialize(ByVal ordered As Currency, ByVal invoiced As Currency, ByVal owner As String)
    If ordered < 0 Or invoiced < 0 Then Err.Raise vbObjectError + 421, "VarianceCase", "Negative amount"
    If Len(Trim$(owner)) = 0 Then Err.Raise vbObjectError + 422, "VarianceCase", "Owner required"
    mOrderedAmount = ordered
    mInvoicedAmount = invoiced
    mOwner = owner
    mState = "RECEIVED"
    mVersion = 1
End Sub

Public Sub Transition(ByVal nextState As String, ByVal expectedVersion As Long)
    If expectedVersion <> mVersion Then Err.Raise vbObjectError + 423, "VarianceCase", "Stale case version"
    If mState = "RECEIVED" And nextState <> "REVIEW" And nextState <> "HELD" Then GoTo InvalidTransition
    If mState = "REVIEW" And nextState <> "APPROVED" And nextState <> "HELD" Then GoTo InvalidTransition
    If mState = "HELD" And nextState <> "REVIEW" And nextState <> "CLOSED" Then GoTo InvalidTransition
    If mState = "APPROVED" And nextState <> "CLOSED" Then GoTo InvalidTransition
    mState = nextState
    mVersion = mVersion + 1
    Exit Sub
InvalidTransition:
    Err.Raise vbObjectError + 424, "VarianceCase", "Illegal state transition"
End Sub
